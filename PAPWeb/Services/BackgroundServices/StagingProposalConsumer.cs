// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Domain.Models.Staging;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.Projects;
using PAPIntegration.Contracts;
using PAPIntegration.Serialization;
using PAPIntegration.Tracing;

namespace PAP.Web.Services.BackgroundServices
{
    public sealed class StagingProposalConsumer : IStagingProposalConsumer
    {
        private readonly StagingContext _stagingContext;
        private readonly PAPContext _papContext;
        private readonly ProjectMachine _projectMachine;
        private readonly ProjectManager _projectManager;
        private readonly IServicePrincipalExecutionScopeFactory _executionScopeFactory;
        private readonly IPersonResolver _personResolver;
        private readonly IMapper _mapper;
        private readonly IOptions<StagingConsumerOptions> _options;
        private readonly ILogger<StagingProposalConsumer> _logger;
        private readonly IBackgroundExecutionContextAccessor _backgroundExecutionContextAccessor;
        private readonly IAuthorizationService _authorization;

        public StagingProposalConsumer(
            StagingContext stagingContext,
            PAPContext papContext,
            ProjectMachine projectMachine,
            ProjectManager projectManager,
            IServicePrincipalExecutionScopeFactory executionScopeFactory,
            IPersonResolver personResolver,
            IMapper mapper,
            IOptions<StagingConsumerOptions> options,
            ILogger<StagingProposalConsumer> logger,
            IBackgroundExecutionContextAccessor backgroundExecutionContextAccessor,
            IAuthorizationService authorization
            )
        {
            _stagingContext = stagingContext;
            _papContext = papContext;
            _projectMachine = projectMachine;
            _projectManager = projectManager;
            _executionScopeFactory = executionScopeFactory;
            _personResolver = personResolver;
            _mapper = mapper;
            _options = options;
            _logger = logger;
            _backgroundExecutionContextAccessor = backgroundExecutionContextAccessor;
            _authorization = authorization;
        }

        public async Task<int> ProcessBatchAsync(CancellationToken cancellationToken)
        {
            var batch = await _stagingContext.StagingProposals
                .Include(x => x.Files)
                .Where(x => x.Status == IntegrationInboxStatus.New)
                .OrderBy(x => x.ReceivedAtUtc)
                .Take(_options.Value.BatchSize)
                .ToListAsync(cancellationToken);

            if (batch.Count == 0)
            {
                return 0;
            }

            foreach (var stagingProposal in batch)
            {
                using (SerilogCorrelationScope.Begin(stagingProposal.CorrelationId!, stagingProposal.ExternalRequestId))
                {
                    // Claim the entry atomically so that two consumers cannot import it concurrently.
                    var startedAt = DateTimeOffset.UtcNow;
                    var claimed = await _stagingContext.StagingProposals
                        .Where(x => x.Id == stagingProposal.Id && x.Status == IntegrationInboxStatus.New)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(x => x.Status, IntegrationInboxStatus.Processing)
                            .SetProperty(x => x.Attempts, x => x.Attempts + 1)
                            .SetProperty(x => x.ProcessingStartedAtUtc, startedAt), cancellationToken);

                    if (claimed == 0)
                    {
                        continue;
                    }

                    // ExecuteUpdate bypasses the change tracker; keep its values in sync.
                    stagingProposal.Status = IntegrationInboxStatus.Processing;
                    stagingProposal.Attempts++;
                    stagingProposal.ProcessingStartedAtUtc = startedAt;

                    try
                    {
                        var executionContext = await _executionScopeFactory.CreateAsync(
                            _options.Value.ServicePrincipalClientId,
                            stagingProposal.TenantId.ToString(),
                            cancellationToken);

                        using (_backgroundExecutionContextAccessor.BeginScope(
                                   executionContext.Principal,
                                   executionContext.TenantId))
                        {
                            await ImportAsync(stagingProposal, executionContext.Principal, cancellationToken);
                        }

                        stagingProposal.Status = IntegrationInboxStatus.Processed;
                        stagingProposal.ProcessedAtUtc = DateTimeOffset.UtcNow;
                        stagingProposal.LastError = null;

                        await _stagingContext.SaveChangesAsync(cancellationToken);

                        _logger.LogInformation(
                            "StagingProposal {StagingProposalId} processed successfully.",
                            stagingProposal.Id);
                    }
                    catch (Exception ex)
                    {
                        stagingProposal.Status = IntegrationInboxStatus.Failed;
                        stagingProposal.LastError = ex.Message;

                        await _stagingContext.SaveChangesAsync(cancellationToken);

                        _logger.LogError(
                            ex,
                            "Failed to process StagingProposal {StagingProposalId}.",
                            stagingProposal.Id);
                    }
                }
            }

            return batch.Count;
        }

        private async Task ImportAsync(
            StagingProposal stagingProposal,
            ClaimsPrincipal principal,
            CancellationToken cancellationToken)
        {
            var tenantId = stagingProposal.TenantId.ToString();

            if (stagingProposal.PapProjectId is int projectId)
            {
                var existingProject = await _papContext.Projects
                    .AsNoTracking()
                    .SingleOrDefaultAsync(x => x.ID == projectId, cancellationToken);

                if (existingProject is null || existingProject.Tenant != tenantId)
                {
                    throw new InvalidOperationException($"PAP project {projectId} for staging proposal {stagingProposal.Id} was not found in the expected tenant.");
                }

                await BeginReviewIfDraftAsync(existingProject, principal, cancellationToken);
                return;
            }

            await RequirePermissionAsync(principal, tenantId, PAPPermissions.Integration.Create);

            await using var transaction = await _papContext.Database.BeginTransactionAsync(cancellationToken);

            var payload = IntegrationJsonSerializer.Deserialize<ProposalImportPayload>(stagingProposal.PayloadJson);

            var currentPerson = await _personResolver.GetCurrentPersonAsync(cancellationToken) 
                ?? throw new InvalidOperationException("Current service principal could not be resolved to a Person.");
            
            var project = _mapper.Map<Project>(payload.Project);
            project.Tenant = tenantId;
            project.Requester = currentPerson;
            project.PublicID = await _projectManager.CreateDraftIdAsync(
                currentPerson.PrincipalId, project.Tenant, cancellationToken);
            project.PetName = await _projectManager.GetAvailablePetNameAsync(project.PetName,
                cancellationToken: cancellationToken);

            var dataRequest = _mapper.Map<DataRequest>(payload.DataRequest);

            foreach (var file in stagingProposal.Files)
            {
                var papFile = MapToPapFile(file, currentPerson);
                project.Files.Add(papFile);
            }

            project.DataRequests.Add(dataRequest);

            project.Timeline.Add(new ProjectTimeline
            {
                CreationDate = DateTimeOffset.UtcNow,
                Status = project.Status,
                Person = currentPerson,
                Comment = $"Projekt ({stagingProposal.ExternalRequestId}) durch Schnittstellen-Import angelegt"
            });

            project.Timeline.Add(new ProjectTimeline
            {
                CreationDate = DateTimeOffset.UtcNow.AddSeconds(1),
                Status = ProjectStatus.Review,
                Person = currentPerson,
                Comment = $"Projekt ({stagingProposal.ExternalRequestId}) durch Schnittstellen-Import eingereicht"
            });

            _papContext.Projects.Add(project);
            await _papContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            // Record the PAP database key before any further steps that might fail.
            stagingProposal.PapProjectId = project.ID;
            await _stagingContext.SaveChangesAsync(cancellationToken);

            await BeginReviewIfDraftAsync(project, principal, cancellationToken);
        }

        private async Task BeginReviewIfDraftAsync(Project project, ClaimsPrincipal principal, CancellationToken cancellationToken)
        {
            if (project.Status != ProjectStatus.Draft)
            {
                return;
            }

            await RequirePermissionAsync(principal, project.Tenant, PAPPermissions.Integration.Submit);

            cancellationToken.ThrowIfCancellationRequested();
            if (!_projectMachine.InitializeMachine(project.ID))
            {
                throw new InvalidOperationException($"PAP project {project.ID} could not be initialized for review.");
            }

            await _projectMachine.SetTriggerAsync(ProjectMachine.ProjectTriggers.BeginReview);
        }

        // the interface role grants Integration.* per tenant; a missing permission fails the proposal
        private async Task RequirePermissionAsync(ClaimsPrincipal principal, string tenantId, string permission)
        {
            if (!await _authorization.AuthorizePermissionInTenantAsync(principal, tenantId, permission))
            {
                throw new UnauthorizedAccessException($"Service principal lacks {permission} in tenant {tenantId}.");
            }
        }

        private static PAPFile MapToPapFile(StagingProposalFile file, Person uploader)
        {
            return new PAPFile
            {
                UploaderPerson = uploader,
                Content = file.Content,
                ContentType = file.ContentType,
                FileName = file.FileName,
                UploadDate = file.CreatedAtUtc,
                FileType = file.FileCategory switch
                {
                    StagingFileCategory.EthicsVote => FileType.EthicsCommittee,
                    StagingFileCategory.ProposalPdf => FileType.ProjectDescription,
                    StagingFileCategory.FeasibilityQuery => FileType.ProjectDescription,
                    StagingFileCategory.GeneralAppendix => FileType.ProjectDescription,
                    _ => FileType.ProjectDescription
                }
            };
        }
    }
}
