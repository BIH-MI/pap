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
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// S1 (B-01): a permission held in tenant B must not grant anything on a resource of tenant A.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class TenantIsolationTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        [Fact]
        public async Task CoordinatorPermissionOfTenantB_DoesNotOpenForeignProjectOfTenantA()
        {
            using var client = fixture.Factory.CreateClientFor(P.RequesterACoordinatorB.UserId);

            var response = await client.GetAsync($"/Project/Details/{P.CommitteeProjectA}");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        }

        [Fact]
        public async Task CoordinatorPermissionOfTenantB_DoesNotRevealInternalCommentOfOwnProjectInA()
        {
            using var client = fixture.Factory.CreateClientFor(P.RequesterACoordinatorB.UserId);

            var response = await client.GetAsync($"/Project/Details/{P.MixedOwnProjectA}");
            var html = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.DoesNotContain(Personas.InternalCommentMarker, html);
        }

        [Fact]
        public async Task AssignedCoordinatorOfTenantA_SeesInternalComment()
        {
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var html = await (await client.GetAsync($"/Project/Details/{P.MixedOwnProjectA}")).Content.ReadAsStringAsync();

            Assert.Contains(Personas.InternalCommentMarker, html);
        }

        [Fact]
        public async Task Requester_OpensMaterialFormOfOwnBiobankDraft()
        {
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var response = await client.GetAsync($"/Biobank/Create/{P.DraftProjectA}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Requester_CannotOpenDataRequestFormForBiobankProject()
        {
            // tenant A is Biobank: the DIZ module (data request) is not available for its projects
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var response = await client.GetAsync($"/DIZ/Create/{P.DraftProjectA}");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        }

        [Fact]
        public async Task CoordinatorPermissionOfTenantB_DoesNotOpenCommitteeViewOfTenantA()
        {
            using var client = fixture.Factory.CreateClientFor(P.RequesterACoordinatorB.UserId);

            var response = await client.GetAsync($"/Committee/Details/{P.CommitteeProjectA}");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        }
    }
}
