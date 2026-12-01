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

using PAP.Web.Models.Mappers;
using System.ComponentModel.DataAnnotations;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Models.GitLab;
using PAP.Web.Models.RedCap;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Requests;
using PAP.Web.Shared.Tenant;
using PAP.Web.Services.Ldap;

namespace PAP.Web.Services.ExternalDataService
{
    public enum ProjectTransferTarget { RedCap, GitLab }
    public enum ProjectTransferOutcome { Transferred, AlreadyPresent, NotApplicable, Failed, FilesIncomplete }

    public class ProjectExternalTransferService(
        ProjectManager projectManager,
        RequestManager requestManager,
        TenantManager tenantManager,
        DataRequestExportMapper exportMapper,
        IExternalService<ProjectRecord, ProjectRecord, ProjectRecord> redcap,
        IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue> gitlab,
        ILdapService ldapService,
        ExternalIntegrationAvailability availability,
        ILogger<ProjectExternalTransferService> logger)
    {
        // Bounded, process-wide locks also cover retries from different request scopes.
        // Multiple application instances require a distributed lock instead.
        private static readonly SemaphoreSlim[] Gates = Enumerable.Range(0, 128)
            .Select(_ => new SemaphoreSlim(1, 1)).ToArray();

        public async Task TransferApprovedAsync(int projectId)
        {
            await TransferAsync(projectId, ProjectTransferTarget.GitLab);
        }

        public async Task TransferSubmittedAsync(int projectId)
        {
            var project = await projectManager.GetAsync(projectId);
            if (project?.Status != ProjectStatus.Review
                || project.Requester.PrincipalType == PrincipalType.ServicePrincipal)
                return;

            // a follow-up data request (reopened project) goes to GitLab on approval; the REDCap record exists already
            var reopened = project.Timeline.Any(t => t.Status == ProjectStatus.Completed);
            if (reopened && project.DataRequests.Count > 1)
                return;

            await TransferAsync(projectId, ProjectTransferTarget.RedCap);
        }

        public static bool IsTransferStatusAllowed(ProjectStatus status, ProjectTransferTarget target) => target switch
        {
            ProjectTransferTarget.RedCap => status is ProjectStatus.Review or ProjectStatus.InCommittee or ProjectStatus.Approved,
            ProjectTransferTarget.GitLab => status == ProjectStatus.Approved,
            _ => false
        };

        public async Task<ProjectTransferOutcome> TransferAsync(int projectId, ProjectTransferTarget target)
        {
            if (!availability.IsEnabled(target))
                return ProjectTransferOutcome.NotApplicable;

            var gate = Gates[(int)((uint)projectId % (uint)Gates.Length)];
            await gate.WaitAsync();
            try
            {
                var project = await projectManager.GetAsync(projectId);
                if (project is null || !IsTransferStatusAllowed(project.Status, target))
                    return ProjectTransferOutcome.NotApplicable;

                if (target == ProjectTransferTarget.RedCap
                    && project.Requester.PrincipalType == PrincipalType.ServicePrincipal && !project.Assigned)
                    return ProjectTransferOutcome.NotApplicable;

                var tenant = await tenantManager.GetByIdAsync(project.Tenant);
                if (tenant?.Name != TenantManager.TENANT_DIZ && tenant?.Name != TenantManager.TENANT_BIODIZ)
                    return ProjectTransferOutcome.NotApplicable;

                var dataRequests = await requestManager.GetDataRequestsForProjectAsync(projectId);
                var request = dataRequests.OrderByDescending(r => r.ID).FirstOrDefault();
                if (request is null)
                    return ProjectTransferOutcome.NotApplicable;

                // The initial data request is covered by REDCap; only follow-ups need a GitLab comment.
                if (target == ProjectTransferTarget.GitLab && dataRequests.Count < 2)
                    return ProjectTransferOutcome.NotApplicable;

                return target switch
                {
                    ProjectTransferTarget.RedCap => await TransferRedCapAsync(project, request),
                    ProjectTransferTarget.GitLab => await TransferGitLabAsync(request),
                    _ => throw new ArgumentOutOfRangeException(nameof(target)),
                };
            }
            catch (Exception exception)
            {
                // External outages must not interrupt the project workflow.
                logger.LogError(exception, "{Service} transfer failed for project {ProjectId}", target, projectId);
                return ProjectTransferOutcome.Failed;
            }
            finally
            {
                gate.Release();
            }
        }

        private async Task<ProjectTransferOutcome> TransferRedCapAsync(Project project, DataRequest request)
        {
            if (redcap is not IExternalRecordLookup lookup)
                throw new InvalidOperationException("REDCap record lookup is unavailable.");

            var record = exportMapper.ToProjectRecord(request);
            if (await lookup.RecordExistsAsync(record.record_id))
                return ProjectTransferOutcome.AlreadyPresent;

            if (string.IsNullOrWhiteSpace(record.short_desc))
                throw new InvalidOperationException("REDCap import requires a project description or a description document.");

            if (string.IsNullOrWhiteSpace(record.contact_email) || !new EmailAddressAttribute().IsValid(record.contact_email)
                || string.IsNullOrWhiteSpace(record.contact_pi_email) || !new EmailAddressAttribute().IsValid(record.contact_pi_email))
                throw new InvalidOperationException("REDCap import requires valid contact and PI email addresses.");

            if (project.Requester.PrincipalType == PrincipalType.ServicePrincipal)
            {
                ValidateContactEmail(record.contact_email, nameof(record.contact_email));
                ValidateContactEmail(record.contact2_email, nameof(record.contact2_email));
                ValidateContactEmail(record.contact_pi_email, nameof(record.contact_pi_email));

                var petName = await projectManager.GetAvailablePetNameAsync(project.PetName ?? project.PublicID, project.ID)
                    ?? throw new InvalidOperationException("No valid REDCap project pet name could be generated.");
                if (project.PetName != petName)
                    await projectManager.SetPetnameAsync(project.ID, petName);
                record.akronym = petName;
            }

            var result = await redcap.CreateProjectAsync(record);
            if (!result.Success)
                throw new InvalidOperationException($"REDCap import failed: {result.ErrorMessage}");

            if (redcap is not IExternalFileUploadService upload)
                return ProjectTransferOutcome.Transferred;

            // Existing records, including partially uploaded records, are never changed by retries.
            var filesUploaded = true;
            var ethicsFile = project.EthicsFiles.OrderBy(f => f.ID).FirstOrDefault();
            if (ethicsFile is not null)
                filesUploaded &= await UploadAsync(upload, project.ID, record.record_id, "ethics_clearance_upload2", ethicsFile.Content, ethicsFile.FileName);

            foreach (var (field, file) in DocumentUploads(project))
                filesUploaded &= await UploadAsync(upload, project.ID, record.record_id, field, file.Content, file.FileName);
            return filesUploaded ? ProjectTransferOutcome.Transferred : ProjectTransferOutcome.FilesIncomplete;
        }

        /// <summary>
        /// The document fields doc_upload, doc_upload2 and doc_upload3 are filled without gaps. Projects of the FDPG
        /// import send only their typed files, in the order proposal PDF, feasibility query, data set description;
        /// other projects send their first three description files.
        /// </summary>
        public static IEnumerable<(string Field, PAPFile File)> DocumentUploads(Project project)
        {
            var files = project.ImportedFiles.Any()
                ? new[] { project.ProposalPdfFile, project.FeasibilityQueryFile, project.DataRequestDescriptionFile }
                    .OfType<PAPFile>().ToList()
                : project.DescriptionFiles.OrderBy(f => f.ID).Take(3).ToList();

            for (var i = 0; i < files.Count; i++)
                yield return ($"doc_upload{(i == 0 ? "" : (i + 1).ToString())}", files[i]);
        }

        private void ValidateContactEmail(string? email, string field)
        {
            if (string.IsNullOrWhiteSpace(email)
                || !new EmailAddressAttribute().IsValid(email)
                || !ldapService.IsEmailFromAllowedDomain(email))
                throw new InvalidOperationException($"REDCap contact field {field} requires an email address from an allowed domain.");
        }

        private async Task<bool> UploadAsync(IExternalFileUploadService upload, int projectId, string recordId,
            string field, byte[] content, string fileName)
        {
            try
            {
                if (!await upload.UploadFileAsync(recordId, field, content, fileName))
                    throw new InvalidOperationException("REDCap file upload was rejected.");
                return true;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "REDCap upload failed for project {ProjectId}, record {RecordId}, field {Field}",
                    projectId, recordId, field);
                return false;
            }
        }

        private async Task<ProjectTransferOutcome> TransferGitLabAsync(DataRequest request)
        {
            var template = exportMapper.ToProjectTemplate(request);
            if (gitlab is not IExternalMasterIssueLookup lookup)
                throw new InvalidOperationException("GitLab master issue lookup is unavailable.");
            var issue = await lookup.FindMasterIssueAsync(template.RecordId)
                ?? throw new InvalidOperationException(
                    $"GitLab master issue was not found (record ID {template.RecordId}, data request {request.ID}): " +
                    $"no issue description contains the row \"| Record ID | `{template.RecordId}` |\".");
            if (gitlab is not IExternalCommentService comments)
                throw new InvalidOperationException("GitLab comments are unavailable.");

            var marker = CreateCommentMarker(template.RecordId, request.ID);
            var issueId = issue.Iid.ToString();
            if (await comments.HasCommentAsync(issueId, marker))
                return ProjectTransferOutcome.AlreadyPresent;

            var comment = CreateComment(request.ID, template, marker);
            if (!await comments.AddCommentAsync(issueId, comment))
                throw new InvalidOperationException("GitLab comment was rejected.");
            return ProjectTransferOutcome.Transferred;
        }

        /// <summary>
        /// Builds the approval note. Request texts appear only as inline code inside table rows: GitLab
        /// runs no quick actions (they need a line start), resolves no mentions or references in code,
        /// and renders no HTML, so the text can neither control the issue nor imitate the marker.
        /// </summary>
        public static string CreateComment(int requestId, ProjectTemplate template, string marker) =>
            $"Die Datenanfrage #{requestId} wurde genehmigt. Folgende Angaben liegen vor:\n\n" +
            "| Angabe | Wert |\n" +
            "|--------|------|\n" +
            $"| Datenkategorien | {Cell(template.DataCategories)} |\n" +
            $"| HPC | {Cell(template.HpcNeeded)} |\n" +
            $"| Datenschutz | {Cell(template.PrivacyClearance)} |\n" +
            $"| Pseudonymisierung | {Cell(template.PseudoType)} |\n" +
            $"| Detaillierte Datensatzspezifikation | {Cell(template.Tbc)} |\n\n" +
            marker;

        public static string Cell(string? value)
        {
            var lines = (value ?? string.Empty)
                .Replace("\r\n", "\n").Replace('\r', '\n')
                .Split('\n')
                .Select(line => line.Trim())
                .Where(line => line.Length > 0)
                .Select(line => $"`{line.Replace('`', '\'').Replace("|", "\\|")}`")
                .ToList();
            return lines.Count == 0 ? "–" : string.Join("<br>", lines);
        }

        public static string CreateCommentMarker(string recordId, int requestId) =>
            $"<!-- pap-datarequest:{recordId}:{requestId} -->";
    }
}
