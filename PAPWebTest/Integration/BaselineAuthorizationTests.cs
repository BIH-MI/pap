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
    /// Baseline of the expected, already correct behaviour. Must stay green during the P0a changes.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class BaselineAuthorizationTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        [Fact]
        public async Task Anonymous_ProjectIndex_RedirectsToLogin()
        {
            using var client = fixture.Factory.CreateClientFor(null);

            var response = await client.GetAsync("/Project");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains("/Identity/Account/Login", response.Headers.Location!.ToString());
        }

        [Fact]
        public async Task Requester_SeesOwnDraft()
        {
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var response = await client.GetAsync($"/Project/Details/{P.DraftProjectA}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task AssignedCoordinator_SeesProjectDetails()
        {
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await client.GetAsync($"/Project/Details/{P.CommitteeProjectA}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task CommitteeMember_SeesCommitteeDetails()
        {
            using var client = fixture.Factory.CreateClientFor(P.CommitteeMemberA.UserId);

            var response = await client.GetAsync($"/Committee/Details/{P.CommitteeProjectA}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task CoordinatorOfOtherTenant_CannotOpenProjectDetails()
        {
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorB.UserId);

            var response = await client.GetAsync($"/Project/Details/{P.CommitteeProjectA}");

            Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
