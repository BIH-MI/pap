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

using Testcontainers.PostgreSql;

namespace PAP.Web.Test.Integration.Infrastructure
{
    /// <summary>
    /// Starts one PostgreSQL container and one PAPWeb test host for all integration tests
    /// of the collection and seeds the personas once. Tests that mutate data create their own objects.
    /// </summary>
    public sealed class IntegrationFixture : IAsyncLifetime
    {
        private const string DbUser = "pap";
        private const string DbPassword = "pap-test";

        private readonly PostgreSqlContainer container = new PostgreSqlBuilder()
            .WithImage("postgres:15.6")
            .WithUsername(DbUser)
            .WithPassword(DbPassword)
            .Build();

        public PapWebFactory Factory { get; private set; } = default!;
        public Personas Personas { get; private set; } = default!;

        public async ValueTask InitializeAsync()
        {
            await container.StartAsync();

            Factory = new PapWebFactory(container.Hostname, container.GetMappedPublicPort(5432), DbUser, DbPassword);

            // creating a client starts the host: migrations and base seed (admin, tenants) run in Program
            Factory.CreateClient().Dispose();

            Personas = await PersonaSeeder.SeedAsync(Factory.Services);
        }

        public async ValueTask DisposeAsync()
        {
            if (Factory is not null)
                await Factory.DisposeAsync();

            await container.DisposeAsync();
        }
    }

    [CollectionDefinition(Name)]
    public class IntegrationCollection : ICollectionFixture<IntegrationFixture>
    {
        public const string Name = "Integration";
    }
}
