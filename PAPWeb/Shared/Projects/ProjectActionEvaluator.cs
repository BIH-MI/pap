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
using Microsoft.AspNetCore.Authorization;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Shared.Authorization;

namespace PAP.Web.Shared.Projects
{
    public class ProjectActionEvaluator(
        ProjectManager projectManager,
        ProjectMachine projectMachine,
        IAuthorizationService authorizationService)
    {
        public async Task<List<ProjectActionViewModel>> EvaluateAsync(
            int projectId,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var project = await projectManager.GetAsync(projectId);
            if (project is null)
            {
                return [];
            }

            var userEmail = user.Identity?.Name;
            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return [];
            }

            projectMachine.InitializeMachine(projectId);

            var isRequester = EmailEquals(project.Requester?.Email, userEmail);
            var isCoordinator = project.Coordinators.Any(c => EmailEquals(c?.Email, userEmail));
            var isCommitteeMember = project.CommitteeMembers.Any(c => EmailEquals(c?.Email, userEmail));
            var requesterIsServicePrincipal = project.Requester?.PrincipalType ==
                Domain.Models.PAP.User.PrincipalType.ServicePrincipal;

            Task<bool> Can(params string[] permissions) =>
                authorizationService.AuthorizePermissionInTenantAsync(user, project.Tenant, permissions);

            var actions = new List<ProjectActionViewModel>();
            foreach (var trigger in projectMachine.GetPermittedTriggers())
            {
                // one permission per trigger (F06); who may use it follows from the relation to the project
                var allowed = await Can(TransitionPermission(trigger)) && trigger switch
                {
                    // the requester submits; for a service principal requester one of the coordinators resubmits (T05)
                    ProjectMachine.ProjectTriggers.BeginReview =>
                        isRequester || (isCoordinator && requesterIsServicePrincipal),
                    ProjectMachine.ProjectTriggers.Reopen => isRequester,
                    _ => isCoordinator
                };

                if (allowed)
                {
                    actions.Add(new ProjectActionViewModel
                    {
                        ProjectId = projectId,
                        Type = ProjectActionType.StatusTransition,
                        Trigger = trigger
                    });
                }
            }

            // a draft without the required requests can not be submitted yet; the action is still offered, and
            // submitting names the missing requests (ProjectController.SetStatus) instead of a permanent hint
            if (project.Status == ProjectStatus.Draft
                && !actions.Any(a => a.Trigger == ProjectMachine.ProjectTriggers.BeginReview)
                && (isRequester || (isCoordinator && requesterIsServicePrincipal))
                && projectMachine.MissingRequestsMessageKey() is not null
                && await Can(TransitionPermission(ProjectMachine.ProjectTriggers.BeginReview)))
            {
                actions.Add(new ProjectActionViewModel
                {
                    ProjectId = projectId,
                    Type = ProjectActionType.StatusTransition,
                    Trigger = ProjectMachine.ProjectTriggers.BeginReview
                });
            }

            var canOpenCurrentVote = project.Status == ProjectStatus.InCommittee
                && ((isCommitteeMember && await Can(PAPPermissions.Votes.CastOwn, PAPPermissions.Votes.ViewOwn))
                    || (isCoordinator && await Can(PAPPermissions.Votes.ViewResults)));
            if (canOpenCurrentVote)
            {
                actions.Add(new ProjectActionViewModel
                {
                    ProjectId = projectId,
                    Type = ProjectActionType.CurrentCommitteeVote
                });
            }

            if (project.Status == ProjectStatus.InCommittee
                && project.OpenAnswers > 0
                && isCoordinator
                && await Can(PAPPermissions.Committee.SendReminder))
            {
                actions.Add(new ProjectActionViewModel
                {
                    ProjectId = projectId,
                    Type = ProjectActionType.SendReminder
                });
            }

            return actions;
        }

        public async Task<bool> CanSendReminderAsync(
            int projectId,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var actions = await EvaluateAsync(projectId, user, cancellationToken);
            return actions.Any(a => a.Type == ProjectActionType.SendReminder);
        }

        public async Task<bool> CanExecuteStatusTransitionAsync(
            int projectId,
            ClaimsPrincipal user,
            ProjectMachine.ProjectTriggers trigger,
            CancellationToken cancellationToken = default)
        {
            var actions = await EvaluateAsync(projectId, user, cancellationToken);
            // a submission is offered without the required requests, but only executed with them
            return actions.Any(a => a.Type == ProjectActionType.StatusTransition && a.Trigger == trigger)
                && projectMachine.IstriggerAllowed(trigger);
        }

        public static string TransitionPermission(ProjectMachine.ProjectTriggers trigger) => trigger switch
        {
            ProjectMachine.ProjectTriggers.BeginReview => PAPPermissions.Projects.Submit,
            ProjectMachine.ProjectTriggers.ChangedNeeded => PAPPermissions.Projects.RequestChanges,
            ProjectMachine.ProjectTriggers.BeginVote => PAPPermissions.Projects.BeginVote,
            ProjectMachine.ProjectTriggers.Accept => PAPPermissions.Projects.Accept,
            ProjectMachine.ProjectTriggers.Reject => PAPPermissions.Projects.Reject,
            ProjectMachine.ProjectTriggers.Complete => PAPPermissions.Projects.Complete,
            ProjectMachine.ProjectTriggers.Close => PAPPermissions.Projects.Close,
            ProjectMachine.ProjectTriggers.Reopen => PAPPermissions.Projects.Reopen,
            _ => throw new ArgumentOutOfRangeException(nameof(trigger), trigger, "No permission for this trigger")
        };

        private static bool EmailEquals(string? left, string? right) =>
            !string.IsNullOrWhiteSpace(left)
            && !string.IsNullOrWhiteSpace(right)
            && string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
    }
}
