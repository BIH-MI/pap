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
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// Roles are created with the form of the roles page. There is no separate create page: GET /Roles/Create had no
    /// view and answered 500; it is gone.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RolesCreateTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        [Fact]
        public async Task CreatePage_DoesNotExist()
        {
            using var client = fixture.Factory.CreateClientFor(P.Admin.UserId);

            var response = await client.GetAsync("/Roles/Create");

            Assert.NotEqual(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.True(response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed, response.StatusCode.ToString());
        }

        [Fact]
        public async Task FormOfTheRolesPage_CreatesTheRole()
        {
            var name = $"Role{Guid.NewGuid():N}";
            using var client = fixture.Factory.CreateClientFor(P.Admin.UserId);

            var response = await client.PostFormAsync("/Roles/Create", "/Roles", [new("Name", name), new("Description", "test role")]);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            using var scope = fixture.Factory.Services.CreateScope();
            var identity = scope.ServiceProvider.GetRequiredService<IdentityContext>();
            identity.DisableTenantFilter = true;
            Assert.True(await identity.Roles.AnyAsync(r => r.Name == name));
        }
    }
}
