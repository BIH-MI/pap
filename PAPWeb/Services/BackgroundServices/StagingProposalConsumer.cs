using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Domain.Models.Staging;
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
        private readonly IServicePrincipalExecutionScopeFactory _executionScopeFactory;
        private readonly IPersonResolver _personResolver;
        private readonly IMapper _mapper;
        private readonly IOptions<StagingConsumerOptions> _options;
        private readonly ILogger<StagingProposalConsumer> _logger;
        private readonly IBackgroundExecutionContextAccessor _backgroundExecutionContextAccessor;

        public StagingProposalConsumer(
            StagingContext stagingContext,
            PAPContext papContext,
            ProjectMachine projectMachine,
            IServicePrincipalExecutionScopeFactory executionScopeFactory,
            IPersonResolver personResolver,
            IMapper mapper,
            IOptions<StagingConsumerOptions> options,
            ILogger<StagingProposalConsumer> logger,
            IBackgroundExecutionContextAccessor backgroundExecutionContextAccessor
            )
        {
            _stagingContext = stagingContext;
            _papContext = papContext;
            _projectMachine = projectMachine;
            _executionScopeFactory = executionScopeFactory;
            _personResolver = personResolver;
            _mapper = mapper;
            _options = options;
            _logger = logger;
            _backgroundExecutionContextAccessor = backgroundExecutionContextAccessor;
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
                    try
                    {
                        stagingProposal.Status = IntegrationInboxStatus.Processing;
                        await _stagingContext.SaveChangesAsync(cancellationToken);

                        var executionContext = await _executionScopeFactory.CreateAsync(
                            _options.Value.ServicePrincipalClientId,
                            stagingProposal.TenantId.ToString(),
                            cancellationToken);

                        using (_backgroundExecutionContextAccessor.BeginScope(
                                   executionContext.Principal,
                                   executionContext.TenantId))
                        {
                            await ImportAsync(stagingProposal, cancellationToken);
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
            CancellationToken cancellationToken)
        {
            await using var transaction = await _papContext.Database.BeginTransactionAsync(cancellationToken);

            var payload = IntegrationJsonSerializer.Deserialize<ProposalImportPayload>(stagingProposal.PayloadJson);

            var currentPerson = await _personResolver.GetCurrentPersonAsync(cancellationToken) 
                ?? throw new InvalidOperationException("Current service principal could not be resolved to a Person.");
            
            var project = _mapper.Map<Project>(payload.Project);
            project.Tenant = stagingProposal.TenantId.ToString();
            project.Requester = currentPerson;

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

            _projectMachine.InitializeMachine(project.ID);
            await _projectMachine.SetTriggerAsync(ProjectMachine.ProjectTriggers.BeginReview);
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
