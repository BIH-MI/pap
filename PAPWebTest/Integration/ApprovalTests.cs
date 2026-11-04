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
    /// S2 (B-02): endpoints with an explicit permission additionally require an approved, not deactivated account.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ApprovalTests(IntegrationFixture fixture)
    {
        private const string RegistrationStatus = "/Identity/Account/RegistrationStatus";

        private Personas P => fixture.Personas;

        [Theory]
        [InlineData("/Project/Initiate")]
        [InlineData("/Project")]
        public async Task UnapprovedUser_WithRequesterRole_IsSentToRegistrationStatus(string url)
        {
            using var client = fixture.Factory.CreateClientFor(P.Unapproved.UserId);

            var response = await client.GetAsync(url);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith(RegistrationStatus, response.Headers.Location!.OriginalString);
        }

        [Fact]
        public async Task DeactivatedCoordinator_IsDeniedOnNextRequest()
        {
            // S9: a deactivated account loses all rights (cookie sessions are ended, see RevocationTests)
            using var client = fixture.Factory.CreateClientFor(P.DeactivatedCoordinatorA.UserId);

            var response = await client.GetAsync("/Project");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task TemporaryLockoutAfterFailedLogins_DoesNotEndExistingSession()
        {
            // otherwise anybody could end a foreign session by entering wrong passwords
            using var client = fixture.Factory.CreateClientFor(P.TemporarilyLockedRequesterA.UserId);

            var response = await client.GetAsync("/Project/Initiate");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task ApprovedRequester_CanInitiateProject()
        {
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var response = await client.GetAsync("/Project/Initiate");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
