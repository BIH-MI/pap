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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// S3 (R-09, A-02, R-01): data changing endpoints only accept POST with antiforgery token.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class MutatingEndpointTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private Task<int> NewDraftAsync() =>
            PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Draft {Guid.NewGuid():N}", P.TenantA, P.Requester.PersonId, ProjectStatus.Draft);

        private async Task<bool> ProjectExistsAsync(int id)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            return await pap.Projects.AnyAsync(p => p.ID == id);
        }

        [Fact]
        public async Task DeleteProject_ViaGet_IsRejectedAndKeepsProject()
        {
            var id = await NewDraftAsync();
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var response = await client.GetAsync($"/Project/DeleteProject/{id}");

            Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
            Assert.True(await ProjectExistsAsync(id));
        }

        [Fact]
        public async Task DeleteProject_PostWithoutAntiforgeryToken_IsRejected()
        {
            var id = await NewDraftAsync();
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var response = await client.PostAsync($"/Project/DeleteProject/{id}", new FormUrlEncodedContent([]));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.True(await ProjectExistsAsync(id));
        }

        [Fact]
        public async Task DeleteProject_PostWithToken_DeletesOwnFirstDraft()
        {
            var id = await NewDraftAsync();
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var response = await client.PostFormAsync($"/Project/DeleteProject/{id}", "/Project", []);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.False(await ProjectExistsAsync(id));
        }

        [Fact]
        public async Task SetStatus_ViaGet_IsRejected()
        {
            var id = await NewDraftAsync();
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var response = await client.GetAsync($"/Project/SetStatus/{id}?Trigger=BeginReview");

            Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
        }

        [Fact]
        public async Task SetStatus_WithoutExpectedState_IsRejected()
        {
            var id = await NewDraftAsync();
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var response = await client.PostFormAsync($"/Project/SetStatus/{id}", $"/Project/Details/{id}",
                [new("Trigger", "BeginReview")]);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task ApproveUser_ViaGet_IsRejected()
        {
            using var client = fixture.Factory.CreateClientFor(P.TenantAdminA.UserId);

            var response = await client.GetAsync($"/Users/Approve/{P.Unapproved.UserId}");

            Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
        }

        [Fact]
        public async Task DeleteMaterial_EndpointNoLongerExists()
        {
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var response = await client.GetAsync($"/Biobank/DeleteMaterial/{P.DraftProjectA}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
