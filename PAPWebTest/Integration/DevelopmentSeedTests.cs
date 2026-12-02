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

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Web.Test.Integration.Infrastructure;
using Testcontainers.PostgreSql;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// The local quick start (docker compose up) runs in Development on an empty database: the demo data
    /// must be seeded before any user is signed in, i.e. without a tenant context.
    /// Uses its own database, because the demo data must not mix with the personas of the other tests.
    /// </summary>
    [Trait("Category", "Integration")]
    public sealed class DevelopmentSeedTests : IAsyncLifetime
    {
        private readonly PostgreSqlContainer container = new PostgreSqlBuilder()
            .WithImage("postgres:15.6")
            .WithUsername("pap")
            .WithPassword("pap-test")
            .Build();

        public async ValueTask InitializeAsync() => await container.StartAsync();

        public ValueTask DisposeAsync() => container.DisposeAsync();

        [Fact]
        public async Task Development_StartsOnAnEmptyDatabase_AndSeedsTheDemoData()
        {
            await using var factory = new PapWebFactory(container.Hostname, container.GetMappedPublicPort(5432),
                "pap", "pap-test", environment: "Development");

            // creating a client starts the host: migrations, base seed and the demo data of Development
            factory.CreateClient().Dispose();

            using var scope = factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<PAPContext>();
            context.DisableTenantFilter = true;
            Assert.True(await context.Projects.AnyAsync(p => p.PublicID == "R_0_2012"));
            Assert.True(await context.Projects.AnyAsync(p => p.PublicID == "AMG_0_2016"));
        }
    }
}
