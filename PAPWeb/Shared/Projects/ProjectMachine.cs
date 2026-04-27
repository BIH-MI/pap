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

using AutoMapper;
using Microsoft.CodeAnalysis;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Models.GitLab;
using PAP.Web.Models.RedCap;
using PAP.Web.Services.Common;
using PAP.Web.Services.EmailService;
using PAP.Web.Services.ExternalDataService;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Requests;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;
using Stateless;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Shared.Projects
{
    public class ProjectMachine(
        ProjectManager projectManager,
        RequestManager requestManager,
        IEmailService emailService,
        UserManager userManager,
        PermissionManager permissionManager,
        TenantManager tenantManager,
        IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue> gitLabService,
        IExternalService<ProjectRecord, ProjectRecord, ProjectRecord> redcapService,
        ILogger<ProjectMachine> logger,
        IMapper automapper,
        IProjectAliasService sut
        )
    {
        public enum ProjectTriggers
        {
            [Display(Name = "BeginVote", ResourceType = typeof(Resources.Resource))]
            BeginVote,
            [Display(Name = "Complete", ResourceType = typeof(Resources.Resource))]
            Complete,
            [Display(Name = "CloseProject", ResourceType = typeof(Resources.Resource))]
            Close,
            [Display(Name = "Reopen", ResourceType = typeof(Resources.Resource))]
            Reopen,
            [Display(Name = "BeginReview", ResourceType = typeof(Resources.Resource))]
            BeginReview,
            [Display(Name = "ChangedNeeded", ResourceType = typeof(Resources.Resource))]
            ChangedNeeded,
            [Display(Name = "Accept", ResourceType = typeof(Resources.Resource))]
            Accept,
            [Display(Name = "Reject", ResourceType = typeof(Resources.Resource))]
            Reject,
        }

        private StateMachine<ProjectStatus, ProjectTriggers> machine = null!;
        private bool _isInitialized;
        public bool IsInitialized => _isInitialized;

        private int _projectId;

        public bool InitializeMachine(int projectId)
        {
            _projectId = projectId;
            if (projectManager.Get(projectId) is null)
            {
                return false;
            }

            machine = new StateMachine<ProjectStatus, ProjectTriggers>(() => projectManager.Get(projectId)!.Status, s => { projectManager.SetStatus(projectId, s).Wait(); });

            machine.Configure(ProjectStatus.Draft)
                .Permit(ProjectTriggers.BeginReview, ProjectStatus.Review)
                .OnEntryFromAsync(ProjectTriggers.ChangedNeeded, OnEntryFromChangeNeeded)
                .OnEntryFromAsync(ProjectTriggers.Reopen, OnEntryFromReopened)
                ;

            machine.Configure(ProjectStatus.Rejected)
                .OnEntryAsync(OnEntryRejectedAsync)
                ;

            machine.Configure(ProjectStatus.Review)
                .PermitIf(ProjectTriggers.ChangedNeeded, ProjectStatus.Draft, CoordinatorsAssigned)
                .PermitIf(ProjectTriggers.Reject, ProjectStatus.Rejected, CoordinatorsAssigned)

                .PermitIf(ProjectTriggers.BeginVote, ProjectStatus.InCommittee, () => CoordinatorsAssigned() && CommitteeAssigned())
                .PermitIf(ProjectTriggers.Accept, ProjectStatus.Approved, CoordinatorsAssigned)

                .OnEntryAsync(OnEntryReviewAsync)
                ;

            machine.Configure(ProjectStatus.InCommittee)
                .PermitIf(ProjectTriggers.Reject, ProjectStatus.Rejected, CommitteeAssigned)
                .PermitIf(ProjectTriggers.Accept, ProjectStatus.Approved, CommitteeAssigned)
                .PermitIf(ProjectTriggers.ChangedNeeded, ProjectStatus.Draft, CommitteeAssigned)
                .OnEntryAsync(OnEntryCommitteeAsync)
                .OnExitAsync(transition =>
                    transition.Trigger is ProjectTriggers.ChangedNeeded
                        ? OnExitFromCommitteeChangeNeeded()
                        : Task.CompletedTask)
                ;

            machine.Configure(ProjectStatus.Approved)
                .Permit(ProjectTriggers.Complete, ProjectStatus.Completed)
                ;
            machine.Configure(ProjectStatus.Completed)
                .Permit(ProjectTriggers.Close, ProjectStatus.Closed)
                .Permit(ProjectTriggers.Reopen, ProjectStatus.Draft)
                .OnEntryAsync(OnEntryCompleteAsync)
                ;

            // string graph = UmlDotGraph.Format(machine.GetInfo());
            _isInitialized = true;
            return _isInitialized;
        }


        private async Task OnEntryCompleteAsync()
        {
            // get the material / data requests that are still requested and set them to open
            var materialRequests = await requestManager.GetMaterialRequestsForProjectAsync(_projectId, RequestStatus.Requested);
            var dataRequests = await requestManager.GetDataRequestsForProjectAsync(_projectId, RequestStatus.Requested);
            var materialListRequests = await requestManager.GetMaterialListRequestsForProjectAsync(_projectId, RequestStatus.Requested);

            foreach (var r in materialRequests)
            {
                await requestManager.SetMaterialRequestStatusAsync(r.ID, RequestStatus.Completed);
            }
            foreach (var r in dataRequests)
            {
                await requestManager.SetDataRequestStatusAsync(r.ID, RequestStatus.Completed);
            }
            foreach (var r in materialListRequests)
            {
                await requestManager.SetMaterialListRequestStatusAsync(r.ID, RequestStatus.Completed);
            }
        }


        public bool CoordinatorsAssigned() => projectManager.Get(_projectId)!.Assigned;


        public bool CommitteeAssigned() => projectManager.Get(_projectId)!.CommitteeMembers.Any();


        public bool AbstractionsExist() => projectManager.Get(_projectId)!.DataAbstractions.Count != 0
            || projectManager.Get(_projectId)!.MaterialAbstractions.Count != 0;


        private async Task OnEntryReviewAsync()
        {
            var p = await projectManager.GetAsync(_projectId);
            var tenant = await tenantManager.GetByIdAsync(p!.Tenant);

            if (!p.RequesterIsPI && !string.IsNullOrEmpty(p.SuperiorEmail))
            {
                if (p.Requester.PrincipalType == Domain.Models.PAP.User.PrincipalType.ServicePrincipal)
                {
                    await emailService.InformInternalPIProjectCreatedAsync(p.Name, p.Superior!, p.PublicID, p.SuperiorEmail);
                }
                else
                {
                    await emailService.InformPIProjectCreatedAsync(p.Name, p.Superior!, p.PublicID, p.SuperiorEmail);
                }
            }

            if (CoordinatorsAssigned())
            {
                // it's an edit
                await emailService.ProjectEditedAsync(p.Name, p.PublicID, p.Requester.Email);

                // if we have here a data request, create a gitlab master issue for internal projects
                if (
                    (tenant!.Name.Equals(TenantManager.TENANT_DIZ) 
                    || tenant!.Name.Equals(TenantManager.TENANT_BIODIZ))
                    && p.Requester.PrincipalType != Domain.Models.PAP.User.PrincipalType.ServicePrincipal)
                {
                    var dataRequest = (await requestManager.GetDataRequestsForProjectAsync(_projectId, RequestStatus.Requested)).FirstOrDefault();

                    if (dataRequest != null)
                    {
                        var template = automapper.Map<ProjectTemplate>(dataRequest);

                        // check if it already exists
                        var issue = await gitLabService.GetProjectAsync(template.RecordId);
                        if (issue is not null && gitLabService is IExternalCommentService commentService)
                        {
                            var comment =
                                $"Es gibt eine Nachforderung zu diesem Projekt. Folgende Angaben wurden dazu gemacht:\n" +
                                $"Datenkategorien: {template.DataCategories}\n" +
                                $"HPC: {template.HpcNeeded}\n" +
                                $"Datenschutz: {template.PrivacyClearance}\n" +
                                $"Pseudonymisierung: {template.PseudoType}\n" +
                                $"Detaillierte Datensatzspezifikation: {template.Tbc}\n";

                            await commentService.AddCommentAsync(issue.Iid.ToString(), comment);
                        }
                    }
                }

                // the content changed, inform coordinators
                await emailService.InformCoordProjectEditedAsync(p.Name, p.PublicID, p.PrimaryCoordinator!.Email);
                await emailService.InformCoordProjectEditedAsync(p.Name, p.PublicID, p.SecondaryCoordinator!.Email);
            }
            else
            {
                // create an offical project id
                string newPublicId = await projectManager.CreatePublicIdAsync(tenant!.Name, tenant!.Id);
                await projectManager.SetPublicIdAsync(p.ID, newPublicId);


                if (string.IsNullOrWhiteSpace(p.Petname)) // projects can have a petname
                {
                    var petname = sut.CreatePetName(newPublicId);
                    await projectManager.SetPetnameAsync(p.ID, petname);
                }

                await emailService.ProjectCreatedAsync(p.Name, p.PublicID, p.Requester.Email);

                var users = await userManager.GetUsersForTenantIdAsync(p.Tenant);
                foreach (var user in users)
                {
                    var roles = await userManager.GetRolesAsync(user.Id);
                    var permissions = roles.SelectMany(r => permissionManager.GetPermissionsAsync(r).Result);
                    if (permissions.Any(p => p.Equals(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.UpdateAll)))) // coordinators
                    {
                        await emailService.InformCoordProjectCreatedAsync(p.Name, p.PublicID, user.Email);
                    }
                }

                // if we have here a first data request, create a redcap project for internal requests
                if (
                    (tenant!.Name.Equals(TenantManager.TENANT_DIZ) 
                    || tenant!.Name.Equals(TenantManager.TENANT_BIODIZ)) 
                        && p.Requester.PrincipalType != Domain.Models.PAP.User.PrincipalType.ServicePrincipal)
                {
                    var dataRequests = await requestManager.GetDataRequestsForProjectAsync(_projectId, RequestStatus.Requested);

                    if (dataRequests.Count == 1) // we say that in this case there exists no redcap project
                    {
                        // map project to record
                        var model = automapper.Map<ProjectRecord>(dataRequests.FirstOrDefault());

                        // create project in redcap
                        var createdResult = await redcapService.CreateProjectAsync(model);

                        if (!createdResult.Success)
                        {
                            logger.LogError("Could not create issue for project {ProjectId}: {ErrorMessage}", _projectId, createdResult.ErrorMessage);
                            return;
                        }

                        if (redcapService is IExternalFileUploadService uploadService)
                        {
                            // are there files available for transmission?
                            if (p.EthicsFiles.Any())
                            {
                                // upload file
                                var efile = p.EthicsFiles.FirstOrDefault();
                                if (efile != null)
                                {
                                    var result = await uploadService.UploadFileAsync(model.record_id,
                                        "ethics_clearance_upload2", efile.Content, efile.FileName);
                                    if (!result)
                                    {
                                        logger.LogError("Error uploading ethicsfile to redcap service for project {ProjectId}", _projectId);
                                    }
                                }
                            }
                            if (p.DescriptionFiles.Any())
                            {
                                var dfiles = p.DescriptionFiles.Take(3).ToList();
                                for (int i = 1; i < dfiles.Count + 1; i++)
                                {
                                    var test = await uploadService.UploadFileAsync(model.record_id,
                                       $"doc_upload{(i > 1 ? i.ToString() : "")}", dfiles[i - 1].Content, dfiles[i - 1].FileName);
                                    if (!test)
                                    {
                                        logger.LogError("Error uploading description file to redcap service for project {ProjectId}", _projectId);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }


        private async Task OnEntryRejectedAsync()
        {
            var p = await projectManager.GetAsync(_projectId);
            var user = await userManager.FindByIdAsync(p.Requester.PrincipalId);
            var reason = p.Timeline.Count > 0 ? p.Timeline.ToList()[p.Timeline.Count - 1].Comment : "-";

            await emailService.ProjectRejectedAsync(p.Name, p.PublicID, reason ?? string.Empty, user!.Email);

            
        }


        private async Task OnExitFromCommitteeChangeNeeded()
        {
            var p = await projectManager.GetAsync(_projectId);

            // inform committee if exists
            if (p!.Timeline.ToList()[p.Timeline.Count - 1].Status == ProjectStatus.InCommittee)
            {
                foreach (var person in p.CommitteeMembers)
                {
                    await emailService.InformCommitteeProjectCorrectionAsync(p.Name, p.PublicID, person.Email);
                }
            }
        }


        private async Task OnEntryFromChangeNeeded()
        {
            var p = await projectManager.GetAsync(_projectId);
            var servicePrincipal = await userManager.GetServicePrincipalAsync(p!.Requester.PrincipalId);
            
            if (servicePrincipal is null)
            {
                var user = await userManager.FindByIdAsync(p.Requester.PrincipalId);
                var reason = p.Timeline.Count > 0 ? p.Timeline.ToList()[p.Timeline.Count - 1].Comment : "-";

                await emailService.ProjectChangeNeededAsync(p.Name, p.PublicID, reason ?? string.Empty, user!.Email);
            }
        }


        private async Task OnEntryFromReopened()
        {
            var p = await projectManager.GetAsync(_projectId);

            if (CoordinatorsAssigned())
            {
                await emailService.ProjectReopenedAsync(p.Name, p.PublicID, p.PrimaryCoordinator!.Email);
                await emailService.ProjectReopenedAsync(p.Name, p.PublicID, p.SecondaryCoordinator!.Email);
            }
        }


        private async Task OnEntryCommitteeAsync()
        {
            // check here if there was any member assigned, if not choose the previous members
            var project = await projectManager.GetAsync(_projectId) ?? throw new Exception("The project given doesn't exists.");

            // send emails to committee members -> last votes can be all open votes or mixed in case of new assignments and old ones
            foreach (var person in project!.LastVotes)
            {
                await emailService.InviteCommitteeAsync(project.Name, project.PublicID, person.Person.Email);
            }
        }

        public bool InCommittee() => machine.IsInState(ProjectStatus.InCommittee);

        public bool InReview() => machine.IsInState(ProjectStatus.Review);

        public bool InActive() => machine.IsInState(ProjectStatus.Approved);

        public bool InDraft() => machine.IsInState(ProjectStatus.Draft);

        public bool Reopened() => projectManager.Get(_projectId)!.Timeline.Any(t => t.Status == ProjectStatus.Completed);

        public bool IstriggerAllowed(ProjectTriggers trigger) => machine.CanFire(trigger);

        public ProjectStatus GetStatus() => machine.State;

        public async Task SetTriggerAsync(ProjectTriggers trigger)
        {
            await machine.FireAsync(trigger);
        }


        public void SetTrigger(ProjectTriggers trigger)
        {
            machine.Fire(trigger);
        }

        public List<ProjectTriggers> GetPermittedTriggers() => [.. machine.PermittedTriggers];

        public async Task SubmitDraftAsync() => await machine.FireAsync(ProjectTriggers.BeginReview);

        public async Task ChangeDraftAsync() => await machine.FireAsync(ProjectTriggers.ChangedNeeded);

        public async Task RejectRequestAsync() => await machine.FireAsync(ProjectTriggers.Reject);

        public async Task StartVoteAsync() => await machine.FireAsync(ProjectTriggers.BeginVote);

        public async Task AcceptRequestAsync() => await machine.FireAsync(ProjectTriggers.Accept);

        public async Task CompleteRequestAsync() => await machine.FireAsync(ProjectTriggers.Complete);

        public async Task ReopenRequest() => await machine.FireAsync(ProjectTriggers.Reopen);

        public async Task CloseRequestAsync() => await machine.FireAsync(ProjectTriggers.Close);
    }
}