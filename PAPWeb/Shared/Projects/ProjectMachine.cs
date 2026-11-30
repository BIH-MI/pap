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

using PAP.Domain.Models.PAP.Request;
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
        ProjectExternalTransferService externalTransfers,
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

        // Comment entered with the current status change; the timeline entry is only written after the transition.
        private string? _statusComment;

        public bool InitializeMachine(int projectId)
        {
            _projectId = projectId;
            if (projectManager.Get(projectId) is null)
            {
                return false;
            }

            machine = new StateMachine<ProjectStatus, ProjectTriggers>(() => projectManager.Get(projectId)!.Status, s => { projectManager.SetStatus(projectId, s).Wait(); });

            machine.Configure(ProjectStatus.Draft)
                .PermitIf(ProjectTriggers.BeginReview, ProjectStatus.Review, HasRequiredRequests)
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
                .OnEntryFromAsync(ProjectTriggers.Accept, () => externalTransfers.TransferApprovedAsync(_projectId))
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
            // Complete all outstanding sample, data and sample-list requests.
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

                // the content changed, inform coordinators
                await emailService.InformCoordProjectEditedAsync(p.Name, p.PublicID, p.PrimaryCoordinator!.Email);
                await emailService.InformCoordProjectEditedAsync(p.Name, p.PublicID, p.SecondaryCoordinator!.Email);
            }
            else
            {
                // create an offical project id
                string newPublicId = await projectManager.CreatePublicIdAsync(tenant!.Name, tenant!.Id);
                await projectManager.SetPublicIdAsync(p.ID, newPublicId);


                if (string.IsNullOrWhiteSpace(p.PetName)) // projects can have a petname
                {
                    var petname = sut.CreatePetName(newPublicId);
                    await projectManager.SetPetnameAsync(p.ID, petname);
                }

                await emailService.ProjectCreatedAsync(p.Name, p.PublicID, p.Requester.Email);

                // eligible coordinators of the project tenant, one query (P1-4)
                foreach (var user in await permissionManager.GetUsersWithAllPermissionsAsync(EligibilityProfiles.Coordinator, p.Tenant))
                {
                    await emailService.InformCoordProjectCreatedAsync(p.Name, p.PublicID, user.Email);
                }

            }
        }


        private async Task OnEntryRejectedAsync()
        {
            var p = await projectManager.GetAsync(_projectId);
            var servicePrincipal = await userManager.GetServicePrincipalAsync(p!.Requester.PrincipalId);

            if (servicePrincipal is null)
            {
                var user = await userManager.FindByIdAsync(p.Requester.PrincipalId);

                if (user?.Email is not null)
                {
                    await emailService.ProjectRejectedAsync(p.Name, p.PublicID, _statusComment ?? string.Empty, user.Email);
                }
            }
        }


        private async Task OnExitFromCommitteeChangeNeeded()
        {
            var p = await projectManager.GetAsync(_projectId);

            // inform committee if exists
            if (p!.LatestTimelineEntry?.Status == ProjectStatus.InCommittee)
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

                if (user?.Email is not null)
                {
                    await emailService.ProjectChangeNeededAsync(p.Name, p.PublicID, _statusComment ?? string.Empty, user.Email);
                }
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

            // a later round without a new assignment: the committee of the previous round votes again, so its members
            // have open votes (shown as open, reminders possible)
            if (project.CurrentRoundWithoutVotes)
            {
                await projectManager.AddInitialVoteRangeAsync(project.ID, [.. project.LastVotes.Select(v => v.Person.ID).Distinct()]);
                project = await projectManager.GetAsync(_projectId) ?? throw new Exception("The project given doesn't exists.");
            }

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

        /// <summary>
        /// Requests needed for the submission: at least one request; a mixed request of a person (tenant BiobankDIZ)
        /// needs a data request and a material or material list request. Imports of service principals contain only
        /// a data request. A follow-up request (reopened project) needs new requests of the same kinds as the initial
        /// request; the requests of the earlier rounds were completed and do not count.
        /// </summary>
        public bool HasRequiredRequests() => MissingRequestsMessageKey() is null;

        /// <summary>
        /// The resource key of the message that names the missing requests, or null when the project can be submitted.
        /// </summary>
        public string? MissingRequestsMessageKey()
        {
            var project = projectManager.Get(_projectId)!;
            if (Reopened())
            {
                var neededData = project.DataRequests.Any(r => !IsOpen(r.Status));
                var neededMaterial = project.MaterialRequests.Any(r => !IsOpen(r.Status))
                    || project.MaterialListRequests.Any(r => !IsOpen(r.Status));
                var newData = project.DataRequests.Any(r => IsOpen(r.Status));
                var newMaterial = project.MaterialRequests.Any(r => IsOpen(r.Status))
                    || project.MaterialListRequests.Any(r => IsOpen(r.Status));

                var missingData = neededData && !newData;
                var missingMaterial = neededMaterial && !newMaterial;
                if (missingData && missingMaterial) return "SubmitFollowUpRequiresDataAndMaterialRequest";
                if (missingData) return "SubmitFollowUpRequiresDataRequest";
                if (missingMaterial) return "SubmitFollowUpRequiresMaterialRequest";
                return newData || newMaterial ? null : "SubmitRequiresRequest";
            }

            var hasData = project.DataRequests.Any();
            var hasMaterial = project.MaterialRequests.Any() || project.MaterialListRequests.Any();
            if (IsMixedRequest())
                return hasData && hasMaterial ? null : "SubmitRequiresDataAndMaterialRequest";
            return hasData || hasMaterial ? null : "SubmitRequiresRequest";
        }

        private static bool IsOpen(RequestStatus status) => status is RequestStatus.Created or RequestStatus.Requested;

        public bool IsMixedRequest()
        {
            var project = projectManager.Get(_projectId)!;
            return project.Requester.PrincipalType != Domain.Models.PAP.User.PrincipalType.ServicePrincipal
                && tenantManager.GetByIdAsync(project.Tenant).Result?.Name == TenantManager.TENANT_BIODIZ;
        }

        public bool Reopened() => projectManager.Get(_projectId)!.Timeline.Any(t => t.Status == ProjectStatus.Completed);

        public bool IstriggerAllowed(ProjectTriggers trigger) => machine.CanFire(trigger);

        public ProjectStatus GetStatus() => machine.State;

        public async Task SetTriggerAsync(ProjectTriggers trigger, string? comment = null)
        {
            _statusComment = comment;
            try
            {
                await machine.FireAsync(trigger);
            }
            finally
            {
                _statusComment = null;
            }
        }


        public void SetTrigger(ProjectTriggers trigger)
        {
            machine.Fire(trigger);
        }

        public List<ProjectTriggers> GetPermittedTriggers() => [.. machine.PermittedTriggers];

        public async Task SubmitDraftAsync()
        {
            await machine.FireAsync(ProjectTriggers.BeginReview);
            await OnStatusChangeCommittedAsync(ProjectTriggers.BeginReview);
        }

        public Task OnStatusChangeCommittedAsync(ProjectTriggers trigger) =>
            trigger == ProjectTriggers.BeginReview
                ? externalTransfers.TransferSubmittedAsync(_projectId)
                : Task.CompletedTask;

        public async Task ChangeDraftAsync() => await machine.FireAsync(ProjectTriggers.ChangedNeeded);

        public async Task RejectRequestAsync() => await machine.FireAsync(ProjectTriggers.Reject);

        public async Task StartVoteAsync() => await machine.FireAsync(ProjectTriggers.BeginVote);

        public async Task AcceptRequestAsync() => await machine.FireAsync(ProjectTriggers.Accept);

        public async Task CompleteRequestAsync() => await machine.FireAsync(ProjectTriggers.Complete);

        public async Task ReopenRequest() => await machine.FireAsync(ProjectTriggers.Reopen);

        public async Task CloseRequestAsync() => await machine.FireAsync(ProjectTriggers.Close);
    }
}
