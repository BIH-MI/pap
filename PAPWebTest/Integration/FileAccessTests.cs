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

using System.Net;
using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Authorization;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// S4 (R-02 to R-04): file access is checked against the file's project, the relation to it and the file type.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class FileAccessTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private Task<int> FileAsync(int projectId, FileType type) =>
            PersonaSeeder.CreateFileAsync(fixture.Factory.Services, projectId, type, P.Requester.PersonId);

        private Task<int> AssignedProjectAsync(ProjectStatus status) =>
            PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Files {Guid.NewGuid():N}", P.TenantA, P.Requester.PersonId, status,
                P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId, [P.CommitteeMemberA.PersonId]);

        private async Task<bool> FileExistsAsync(int id)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            return await pap.Files.AnyAsync(f => f.ID == id);
        }

        private async Task<HttpResponseMessage> UploadAsync(HttpClient client, int projectId, string fileType)
        {
            var token = await client.GetAntiforgeryTokenAsync("/Project");
            var content = new MultipartFormDataContent
            {
                { new StringContent(fileType), "FileType" },
                { new StringContent(token), HttpTestExtensions.AntiforgeryField }
            };
            var file = new ByteArrayContent("upload"u8.ToArray());
            file.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
            content.Add(file, "UploadedFile", "upload.txt");
            return await client.PostAsync($"/File/Create/{projectId}", content);
        }

        private async Task<HttpResponseMessage> DeleteAsync(HttpClient client, int fileId) =>
            await client.PostFormAsync($"/File/Delete/{fileId}", "/Project", []);

        [Fact]
        public async Task Requester_DownloadsOwnRequestDocument()
        {
            var fileId = await FileAsync(P.CommitteeProjectA, FileType.EthicsCommittee);
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/File/Show/{fileId}")).StatusCode);
        }

        [Fact]
        public async Task CommitteeMember_DownloadsRequestDocument()
        {
            var fileId = await FileAsync(P.CommitteeProjectA, FileType.ProjectDescription);
            using var client = fixture.Factory.CreateClientFor(P.CommitteeMemberA.UserId);

            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/File/Show/{fileId}")).StatusCode);
        }

        [Fact]
        public async Task UninvolvedUserOfSameTenant_CannotDownloadRequestDocument()
        {
            var fileId = await FileAsync(P.CommitteeProjectA, FileType.EthicsCommittee);
            using var client = fixture.Factory.CreateClientFor(P.UninvolvedA.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/File/Show/{fileId}")).StatusCode);
        }

        [Fact]
        public async Task CommitteeMember_CannotDownloadProjectAttachment()
        {
            // F02: project attachments are not released to committee members
            var fileId = await FileAsync(P.CommitteeProjectA, FileType.ProjectAttachment);
            using var client = fixture.Factory.CreateClientFor(P.CommitteeMemberA.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/File/Show/{fileId}")).StatusCode);
        }

        [Fact]
        public async Task Coordinator_DownloadsProjectAttachment()
        {
            var fileId = await FileAsync(P.CommitteeProjectA, FileType.ProjectAttachment);
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/File/Show/{fileId}")).StatusCode);
        }

        [Fact]
        public async Task LegacyFilePermissions_NoLongerGrantAttachments()
        {
            // P1-3b: attachments are decided by ProjectAttachments.View, not by Files.View and Projects.UpdateAll
            var fileId = await FileAsync(P.CommitteeProjectA, FileType.ProjectAttachment);
            var legacy = await PersonaSeeder.CreateTestUserWithPermissionsAsync(fixture.Factory.Services, P.TenantA,
                LegacyPermissions.ViewFiles, LegacyPermissions.UpdateAllProjects, LegacyPermissions.ViewProjects);
            using var client = fixture.Factory.CreateClientFor(legacy.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/File/Show/{fileId}")).StatusCode);
        }

        [Fact]
        public async Task AttachmentReadScope_CoversTheTenant()
        {
            var fileId = await FileAsync(P.CommitteeProjectA, FileType.ProjectAttachment);
            var reader = await PersonaSeeder.CreateTestUserWithPermissionsAsync(fixture.Factory.Services, P.TenantA,
                PAPPermissions.ProjectAttachments.View);
            using var client = fixture.Factory.CreateClientFor(reader.UserId);

            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/File/Show/{fileId}")).StatusCode);
        }

        [Fact]
        public async Task AttachmentReadScope_DoesNotAllowChanges()
        {
            var id = await AssignedProjectAsync(ProjectStatus.Review);
            var fileId = await FileAsync(id, FileType.ProjectAttachment);
            var reader = await PersonaSeeder.CreateTestUserWithPermissionsAsync(fixture.Factory.Services, P.TenantA,
                PAPPermissions.ProjectAttachments.View);
            using var client = fixture.Factory.CreateClientFor(reader.UserId);

            // this user cannot open the project list, so the token comes from the own account page
            var response = await client.PostFormAsync($"/File/Delete/{fileId}", "/Identity/Manage", []);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.True(await FileExistsAsync(fileId));
        }

        [Fact]
        public async Task FileOfOtherTenant_IsNotFound()
        {
            var fileId = await FileAsync(P.CommitteeProjectA, FileType.EthicsCommittee);
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorB.UserId);

            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/File/Show/{fileId}")).StatusCode);
        }

        [Fact]
        public async Task RequestDocuments_CannotBeAddedViaAttachmentEndpoint()
        {
            // request documents are only changed through the request forms; the requester has no attachment permission
            using var requester = fixture.Factory.CreateClientFor(P.Requester.UserId);
            using var coordinator = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await UploadAsync(requester, P.CommitteeProjectA, nameof(FileType.EthicsCommittee))).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await UploadAsync(coordinator, P.CommitteeProjectA, nameof(FileType.EthicsCommittee))).StatusCode);
        }

        [Fact]
        public async Task RequestDocuments_CannotBeDeletedViaAttachmentEndpoint()
        {
            var fileId = await FileAsync(P.CommitteeProjectA, FileType.EthicsCommittee);
            using var requester = fixture.Factory.CreateClientFor(P.Requester.UserId);
            using var coordinator = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await DeleteAsync(requester, fileId)).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await DeleteAsync(coordinator, fileId)).StatusCode);
            Assert.True(await FileExistsAsync(fileId));
        }

        [Fact]
        public async Task AssignedCoordinator_UploadsAndDeletesAttachmentOutsideDraft()
        {
            var projectId = await AssignedProjectAsync(ProjectStatus.Review);
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            Assert.Equal(HttpStatusCode.OK, (await UploadAsync(client, projectId, nameof(FileType.ProjectAttachment))).StatusCode);

            var fileId = await FileAsync(projectId, FileType.ProjectAttachment);
            Assert.Equal(HttpStatusCode.OK, (await DeleteAsync(client, fileId)).StatusCode);
            Assert.False(await FileExistsAsync(fileId));
        }

        [Fact]
        public async Task AssignedCoordinator_CannotChangeAttachmentsInDraft()
        {
            var projectId = await AssignedProjectAsync(ProjectStatus.Draft);
            var fileId = await FileAsync(projectId, FileType.ProjectAttachment);
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await UploadAsync(client, projectId, nameof(FileType.ProjectAttachment))).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await DeleteAsync(client, fileId)).StatusCode);
            Assert.True(await FileExistsAsync(fileId));
        }

        [Fact]
        public async Task CoordinatorOfOtherTenant_CannotDeleteAttachment()
        {
            var fileId = await FileAsync(P.CommitteeProjectA, FileType.ProjectAttachment);
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorB.UserId);

            Assert.Equal(HttpStatusCode.NotFound, (await DeleteAsync(client, fileId)).StatusCode);
            Assert.True(await FileExistsAsync(fileId));
        }
    }
}
