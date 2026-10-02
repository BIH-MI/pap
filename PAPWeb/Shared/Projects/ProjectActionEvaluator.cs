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

            var canUpdateRequests = await authorizationService.AuthorizePermissionAsync(
                user,
                PAPPermissions.NameFor(PAPResource.Requests, PAPAction.Update),
                project.Tenant);
            var canUpdateAllStatus = await authorizationService.AuthorizePermissionAsync(
                user,
                PAPPermissions.NameFor(PAPResource.Status, PAPAction.UpdateAll),
                project.Tenant);
            var canViewVotes = await authorizationService.AuthorizePermissionAsync(
                user,
                PAPPermissions.NameFor(PAPResource.Votes, PAPAction.View),
                project.Tenant);
            var canUpdateAllProjects = await authorizationService.AuthorizePermissionAsync(
                user,
                PAPPermissions.NameFor(PAPResource.Projects, PAPAction.UpdateAll),
                project.Tenant);
            var canAssignActors = await authorizationService.AuthorizePermissionAsync(
                user,
                PAPPermissions.NameFor(PAPResource.Actors, PAPAction.Assign),
                project.Tenant);

            var actions = new List<ProjectActionViewModel>();
            foreach (var trigger in projectMachine.GetPermittedTriggers())
            {
                var allowed = trigger switch
                {
                    ProjectMachine.ProjectTriggers.BeginReview =>
                        (canUpdateRequests && isRequester)
                        || (canUpdateAllStatus && isCoordinator && requesterIsServicePrincipal),
                    ProjectMachine.ProjectTriggers.Reopen =>
                        canUpdateRequests && isRequester,
                    _ => canUpdateAllStatus && isCoordinator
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

            var canOpenCurrentVote = project.Status == ProjectStatus.InCommittee
                && ((isCommitteeMember && canViewVotes) || (isCoordinator && canUpdateAllProjects));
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
                && canAssignActors)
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
            return actions.Any(a => a.Type == ProjectActionType.StatusTransition && a.Trigger == trigger);
        }

        private static bool EmailEquals(string? left, string? right) =>
            !string.IsNullOrWhiteSpace(left)
            && !string.IsNullOrWhiteSpace(right)
            && string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
    }
}
