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
using PAP.Domain.Models.PAP.User;
using PAP.Web.Models.GitLab;
using PAP.Web.Models.RedCap;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Requests;
using PAP.Web.Shared.Tenant;

namespace PAP.Web.Services.ExternalDataService
{
    public class ProjectExternalCardService(
        ProjectManager projects,
        RequestManager requests,
        TenantManager tenants,
        IntHasher hasher,
        IAuthorizationService authorization,
        IExternalService<ProjectRecord, ProjectRecord, ProjectRecord> redcap,
        IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue> gitlab,
        ExternalIntegrationAvailability availability,
        ILogger<ProjectExternalCardService> logger)
    {
        public bool IsEnabled(ProjectTransferTarget target) => availability.IsEnabled(target);

        public async Task<List<ExternalProjectCardViewModel>> GetCardsAsync(int projectId, ClaimsPrincipal user)
        {
            var result = new List<ExternalProjectCardViewModel>();
            var redCapCard = await GetAsync(projectId, ProjectTransferTarget.RedCap, user);
            if (redCapCard is not null)
                result.Add(redCapCard);

            // Share the REDCap lookup with the GitLab card; a failed lookup is not "record missing".
            var gitLabCard = await GetAsync(projectId, ProjectTransferTarget.GitLab, user, redCapCard: redCapCard);
            if (gitLabCard is not null)
                result.Add(gitLabCard);
            return result;
        }

        /// <summary>Assigned coordinator who may retry a failed transfer.</summary>
        public async Task<bool> CanManageAsync(Project project, ClaimsPrincipal user) =>
            !string.IsNullOrWhiteSpace(user.Identity?.Name)
            && project.Coordinators.Any(c => string.Equals(c?.Email, user.Identity.Name, StringComparison.OrdinalIgnoreCase))
            && await authorization.AuthorizePermissionInTenantAsync(user, project.Tenant, PAPPermissions.Projects.RetryExternalTransfer);

        /// <summary>Requester or assigned coordinator who may see the transfer status.</summary>
        public async Task<bool> CanViewAsync(Project project, ClaimsPrincipal user) =>
            !string.IsNullOrWhiteSpace(user.Identity?.Name)
            && (string.Equals(project.Requester?.Email, user.Identity.Name, StringComparison.OrdinalIgnoreCase)
                || project.Coordinators.Any(c => string.Equals(c?.Email, user.Identity.Name, StringComparison.OrdinalIgnoreCase)))
            && await authorization.AuthorizePermissionInTenantAsync(user, project.Tenant, PAPPermissions.Projects.ViewExternalTransfer);

        public async Task<ExternalProjectCardViewModel?> GetAsync(int projectId, ProjectTransferTarget target,
            ClaimsPrincipal user, ProjectTransferOutcome? outcome = null, ExternalProjectCardViewModel? redCapCard = null)
        {
            var project = await projects.GetAsync(projectId);
            if (project is null || string.IsNullOrWhiteSpace(user.Identity?.Name) || !availability.IsEnabled(target))
                return null;
            // REDCap and GitLab take part only from the first submission on; a draft never shows a transfer
            if (!project.WasSubmitted)
                return null;
            // a draft returned for correction is the requester's turn; GitLab has nothing to show before the next submission
            if (target == ProjectTransferTarget.GitLab && project.Status == ProjectStatus.Draft)
                return null;
            if (!await CanViewAsync(project, user))
                return null;
            var canManage = await CanManageAsync(project, user);

            var tenant = await tenants.GetByIdAsync(project.Tenant);
            if (tenant?.Name != TenantManager.TENANT_DIZ && tenant?.Name != TenantManager.TENANT_BIODIZ)
                return null;
            var dataRequests = await requests.GetDataRequestsForProjectAsync(projectId);
            var latest = dataRequests.OrderByDescending(r => r.ID).FirstOrDefault();
            if (latest is null)
                return null;

            var model = new ExternalProjectCardViewModel
            {
                ProjectId = projectId, Target = target, RecordId = hasher.HashInt(projectId),
                CanManage = canManage, Outcome = outcome,
                ManualRedCapTransfer = target == ProjectTransferTarget.RedCap
                    && project.Requester.PrincipalType == PrincipalType.ServicePrincipal,
                PrerequisiteSatisfied = target != ProjectTransferTarget.GitLab,
                TransferApplicable = ProjectExternalTransferService.IsTransferStatusAllowed(project.Status, target)
                    && (target == ProjectTransferTarget.RedCap
                        ? project.Requester.PrincipalType != PrincipalType.ServicePrincipal || project.Assigned
                        : dataRequests.Count > 1)
            };

            try
            {
                if (target == ProjectTransferTarget.RedCap)
                {
                    var lookup = redcap as IExternalRecordLookup
                        ?? throw new InvalidOperationException("REDCap lookup is unavailable.");
                    model.Exists = await lookup.RecordExistsAsync(model.RecordId);
                    model.Transferred = model.Exists;
                }
                else
                {
                    // GitLab is provisioned asynchronously by a worker after the REDCap import.
                    if (redCapCard is not null)
                    {
                        if (redCapCard.StatusUnavailable && redCapCard.Exists != true)
                        {
                            model.StatusUnavailable = true;
                            return model;
                        }
                        if (redCapCard.Exists != true)
                            return model;
                    }
                    else
                    {
                        var redcapLookup = redcap as IExternalRecordLookup
                            ?? throw new InvalidOperationException("REDCap lookup is unavailable.");
                        if (!await redcapLookup.RecordExistsAsync(model.RecordId))
                            return model;
                    }
                    model.PrerequisiteSatisfied = true;
                    var lookup = gitlab as IExternalMasterIssueLookup
                        ?? throw new InvalidOperationException("GitLab lookup is unavailable.");
                    var issue = await lookup.FindMasterIssueAsync(model.RecordId);
                    model.Exists = issue is not null;
                    if (issue is null)
                        return model;
                    model.ProjectUrl = SafeUrl(issue?.WebUrl);
                    model.LinksUnavailable = issue is not null && model.ProjectUrl is null;
                    if (model.TransferApplicable)
                    {
                        var comments = gitlab as IExternalCommentService
                            ?? throw new InvalidOperationException("GitLab comment lookup is unavailable.");
                        model.Transferred = issue is not null && await comments.HasCommentAsync(issue.Iid.ToString(),
                            ProjectExternalTransferService.CreateCommentMarker(model.RecordId, latest.ID));
                    }
                }
            }
            catch (Exception exception)
            {
                model.StatusUnavailable = true;
                logger.LogError(exception, "{Service} status lookup failed for project {ProjectId}", target, projectId);
            }

            // A failed read immediately after a confirmed write must not offer another import.
            if (outcome is ProjectTransferOutcome.Transferred or ProjectTransferOutcome.AlreadyPresent or ProjectTransferOutcome.FilesIncomplete)
            {
                model.Exists = true;
                model.Transferred = true;
            }

            if (target == ProjectTransferTarget.RedCap && model.Exists == true)
            {
                model.ProjectUrl = await GetRedCapLinkAsync(model, "neues_projekt");
                model.ServiceRequestUrl = await GetRedCapLinkAsync(model, "redirect_bestehendes_projekt");
            }
            return model;
        }

        private async Task<string?> GetRedCapLinkAsync(ExternalProjectCardViewModel model, string instrument)
        {
            try
            {
                var links = redcap as IExternalSurveyLinks
                    ?? throw new InvalidOperationException("REDCap survey links are unavailable.");
                return SafeUrl(await links.GetSurveyLinkAsync(model.RecordId, instrument))
                    ?? throw new InvalidOperationException("Invalid REDCap survey link.");
            }
            catch (Exception exception)
            {
                model.LinksUnavailable = true;
                logger.LogError(exception, "REDCap link lookup failed for project {ProjectId}, instrument {Instrument}", model.ProjectId, instrument);
                return null;
            }
        }

        private static string? SafeUrl(string? value) =>
            Uri.TryCreate(value, UriKind.Absolute, out var uri) && (uri.Scheme == "https" || uri.Scheme == "http") ? value : null;
    }
}
