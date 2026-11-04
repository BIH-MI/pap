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
    /// S10 (R-12, V18): worker status and control only for system administrators with the operations permissions.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class WorkerAdminTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        [Fact]
        public async Task SystemAdmin_SeesStatusAndControlsWorker()
        {
            using var client = fixture.Factory.CreateClientFor(P.Admin.UserId);

            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/WorkerAdmin")).StatusCode);

            var pause = await client.PostFormAsync("/WorkerAdmin/Pause", "/WorkerAdmin", []);
            Assert.Equal(HttpStatusCode.Redirect, pause.StatusCode);
            Assert.True(fixture.Factory.Worker.Paused);

            var resume = await client.PostFormAsync("/WorkerAdmin/Resume", "/WorkerAdmin", []);
            Assert.Equal(HttpStatusCode.Redirect, resume.StatusCode);
            Assert.False(fixture.Factory.Worker.Paused);
        }

        [Fact]
        public async Task TenantAdminWithOperationsPermission_ButWithoutFlag_IsDenied()
        {
            using var client = fixture.Factory.CreateClientFor(P.TenantAdminA.UserId);
            var calls = fixture.Factory.Worker.ControlCalls;

            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/WorkerAdmin")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PostFormAsync("/WorkerAdmin/Pause", "/", [])).StatusCode);
            Assert.Equal(calls, fixture.Factory.Worker.ControlCalls);
        }

        [Fact]
        public async Task Coordinator_IsDenied()
        {
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/WorkerAdmin")).StatusCode);
        }

        [Fact]
        public async Task Control_ViaGet_IsNotPossible()
        {
            using var client = fixture.Factory.CreateClientFor(P.Admin.UserId);
            var calls = fixture.Factory.Worker.ControlCalls;

            Assert.Equal(HttpStatusCode.MethodNotAllowed, (await client.GetAsync("/WorkerAdmin/Pause")).StatusCode);
            Assert.Equal(calls, fixture.Factory.Worker.ControlCalls);
        }
    }
}
