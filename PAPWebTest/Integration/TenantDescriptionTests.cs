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
    /// <summary>P1-5 (F26): only the system administrator edits the tenant description; the name stays fixed.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class TenantDescriptionTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private async Task<(string Name, string? Description)> TenantAsync(string tenantId)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var identity = scope.ServiceProvider.GetRequiredService<IdentityContext>();
            identity.DisableTenantFilter = true;
            var tenant = await identity.Tenants.AsNoTracking().SingleAsync(t => t.Id == tenantId);
            return (tenant.Name, tenant.Description);
        }

        private static Task<HttpResponseMessage> EditAsync(HttpClient client, string tenantId, string name, string description) =>
            client.PostFormAsync($"/Tenants/Edit/{tenantId}", "/Tenants",
            [
                new("Id", tenantId),
                new("Name", name),
                new("Description", description)
            ]);

        [Fact]
        public async Task SystemAdministrator_EditsTheDescription_ButNotTheName()
        {
            var before = await TenantAsync(P.TenantB);
            var description = $"Description {Guid.NewGuid():N}";
            using var client = fixture.Factory.CreateClientFor(P.Admin.UserId);

            var response = await EditAsync(client, P.TenantB, "Renamed", $"  {description}  ");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            var after = await TenantAsync(P.TenantB);
            Assert.Equal(before.Name, after.Name);
            Assert.Equal(description, after.Description);
            Assert.Contains(description, await (await client.GetAsync("/Tenants")).Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task TenantAdministrator_SeesTheListButCannotEditTheDescription()
        {
            var before = await TenantAsync(P.TenantA);
            using var client = fixture.Factory.CreateClientFor(P.TenantAdminA.UserId);

            var list = await client.GetAsync("/Tenants");
            var response = await EditAsync(client, P.TenantA, before.Name, "changed by tenant admin");

            Assert.Equal(HttpStatusCode.OK, list.StatusCode);
            Assert.DoesNotContain($"/Tenants/Edit/{P.TenantA}", await list.Content.ReadAsStringAsync());
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal(before.Description, (await TenantAsync(P.TenantA)).Description);
        }

        [Fact]
        public async Task TooLongDescription_IsNotSaved()
        {
            var before = await TenantAsync(P.TenantA);
            using var client = fixture.Factory.CreateClientFor(P.Admin.UserId);

            var response = await EditAsync(client, P.TenantA, before.Name, new string('x', 501));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(before.Description, (await TenantAsync(P.TenantA)).Description);
        }
    }
}
