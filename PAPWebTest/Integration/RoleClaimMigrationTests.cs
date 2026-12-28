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
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using PAP.Domain.DAL;
using PAP.Web.Data;
using PAP.Web.Shared.Authorization;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// P1-2: the role claim migration runs on a database with the legacy permissions of production, only adds catalog v2
    /// permissions and is reversible.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RoleClaimMigrationTests(IntegrationFixture fixture) : IAsyncLifetime
    {
        private const string Before = "20261021120000_AddOperationsPermissions";
        private const string Migration = "20261023120000_MigrateRoleClaimsToCatalogV2";
        private const string Tenant = "tenant-1";
        private const string ServicePrincipal = "sp-1";

        private string connectionString = default!;

        // legacy permissions of a custom role that copies the coordinator and of one that may only read files
        private static readonly string[] ReadOnlyFiles = [LegacyPermissions.ViewProjects, LegacyPermissions.ViewFiles];

        public async ValueTask InitializeAsync()
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var builder = new NpgsqlConnectionStringBuilder(scope.ServiceProvider.GetRequiredService<IdentityContext>().Database.GetConnectionString())
            {
                Database = $"Identity_Migration_{Guid.NewGuid():N}"
            };
            connectionString = builder.ConnectionString;

            await using var context = CreateContext();
            await context.GetService<IMigrator>().MigrateAsync(Before);

            await ExecuteAsync($"""
                INSERT INTO "PAP"."Tenant" ("Id", "Name") VALUES ('{Tenant}', 'Biobank');
                INSERT INTO "PAP"."ServicePrincipal" ("Id", "ClientId", "DisplayName", "IsActive", "CreatedAtUtc")
                    VALUES ('{ServicePrincipal}', 'client', 'Import', true, now());
                """);
            await CreateRoleAsync("Requester", LegacyRoleClaims.Requester);
            await CreateRoleAsync("Coordinator", LegacyRoleClaims.Coordinator);
            await CreateRoleAsync("Voter", LegacyRoleClaims.Voter);
            await CreateRoleAsync("Administrator", LegacyRoleClaims.Administrator);
            await CreateRoleAsync("CoordinatorCopy", LegacyRoleClaims.Coordinator);
            await CreateRoleAsync("VoterCopy", LegacyRoleClaims.Voter);
            await CreateRoleAsync("ReadOnlyFiles", ReadOnlyFiles);
            await CreateRoleAsync("Interface", LegacyRoleClaims.Requester);
            // role names of the production system
            await CreateRoleAsync("Anfragender", LegacyRoleClaims.Requester);
            await CreateRoleAsync("Koordinator", LegacyRoleClaims.Coordinator);
            await CreateRoleAsync("Gremium", LegacyRoleClaims.Voter);
            await CreateRoleAsync("Fakultatives Gremium", LegacyRoleClaims.Voter);
            await ExecuteAsync($"""
                INSERT INTO "PAP"."ServicePrincipalRoleTenant" ("RoleId", "ServicePrincipalId", "TenantId")
                    VALUES ('Interface', '{ServicePrincipal}', '{Tenant}');
                """);
        }

        public async ValueTask DisposeAsync()
        {
            NpgsqlConnection.ClearAllPools();
            var database = new NpgsqlConnectionStringBuilder(connectionString).Database;
            await using var connection = new NpgsqlConnection(new NpgsqlConnectionStringBuilder(connectionString) { Database = "postgres" }.ConnectionString);
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{database}\" WITH (FORCE)", connection);
            await command.ExecuteNonQueryAsync();
        }

        private IdentityContext CreateContext() =>
            new(new DbContextOptionsBuilder<IdentityContext>().UseNpgsql(connectionString).Options, null!);

        private async Task ExecuteAsync(string sql)
        {
            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }

        private async Task<List<string>> QueryAsync(string sql)
        {
            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();
            var result = new List<string>();
            while (await reader.ReadAsync())
                result.Add(reader.GetString(0));
            return result;
        }

        // the role id equals its name to keep the assertions readable
        private async Task CreateRoleAsync(string name, IEnumerable<string> permissions)
        {
            var values = string.Join(", ", permissions.Distinct().Select(p => $"('{name}', 'Permission', '{p}')"));
            await ExecuteAsync($"""
                INSERT INTO "PAP"."Role" ("Id", "Name", "NormalizedName", "ConcurrencyStamp", "AssignmentLevel")
                    VALUES ('{name}', '{name}', '{name.ToUpperInvariant()}', '{Guid.NewGuid()}', 1);
                INSERT INTO "PAP"."RoleClaim" ("RoleId", "ClaimType", "ClaimValue") VALUES {values};
                """);
        }

        private Task<List<string>> ClaimsAsync(string role) =>
            QueryAsync($"""SELECT "ClaimValue" FROM "PAP"."RoleClaim" WHERE "RoleId" = (SELECT "Id" FROM "PAP"."Role" WHERE "Name" = '{role}') ORDER BY 1""");

        private async Task<List<string>> CatalogClaimsAsync(string role) =>
            [.. (await ClaimsAsync(role)).Where(PAPPermissions.IsValidPermission).Order()];

        private async Task MigrateAsync(string target)
        {
            await using var context = CreateContext();
            await context.GetService<IMigrator>().MigrateAsync(target);
        }

        [Theory]
        [InlineData("Requester", "Requester")]
        [InlineData("Coordinator", "Coordinator")]
        [InlineData("Voter", "Voter")]
        [InlineData("Administrator", "Administrator")]
        [InlineData("Anfragender", "Requester")]
        [InlineData("Koordinator", "Coordinator")]
        [InlineData("Gremium", "Voter")]
        public async Task StandardRoles_GetExactlyTheirApprovedSet_AndKeepLegacyPermissions(string role, string standardRole)
        {
            var legacy = await ClaimsAsync(role);

            await MigrateAsync(Migration);

            Assert.Equal(StandardRolePermissions.ByRole[standardRole].Order(), await CatalogClaimsAsync(role));
            // names unchanged in catalog v2 follow the approved set, all other legacy permissions stay until P5
            Assert.Empty(legacy.Where(p => !PAPPermissions.IsValidPermission(p)).Except(await ClaimsAsync(role)));
        }

        [Fact]
        public async Task ServicePrincipals_GetTheIntegrationRole()
        {
            await MigrateAsync(Migration);

            Assert.Equal(StandardRolePermissions.Integration.Order(), await CatalogClaimsAsync(StandardRolePermissions.IntegrationRole));
            Assert.Equal(["3"], await QueryAsync("""SELECT "AssignmentLevel"::text FROM "PAP"."Role" WHERE "Name" = 'Integration'"""));
            Assert.Equal(["Integration", "Interface"], await QueryAsync($"""
                SELECT r."Name" FROM "PAP"."ServicePrincipalRoleTenant" s JOIN "PAP"."Role" r ON r."Id" = s."RoleId"
                WHERE s."ServicePrincipalId" = '{ServicePrincipal}' AND s."TenantId" = '{Tenant}' ORDER BY 1
                """));
        }

        [Fact]
        public async Task OtherRoles_AreMappedByRule_WithoutWidening()
        {
            await MigrateAsync(Migration);

            // a copy of the committee member keeps what it can do today, like the optional committee of production
            var committeeCopy = new[]
            {
                PAPPermissions.Projects.View, PAPPermissions.Votes.CastOwn, PAPPermissions.Committee.Comment,
                PAPPermissions.Votes.ViewOwn, PAPPermissions.CommitteeComment.View,
            }.Order();
            Assert.Equal(committeeCopy, await CatalogClaimsAsync("VoterCopy"));
            Assert.Equal(committeeCopy, await CatalogClaimsAsync("Fakultatives Gremium"));

            // reading files without coordinator permissions never includes the coordinators' attachments (F02)
            Assert.Equal([PAPPermissions.Projects.View], await CatalogClaimsAsync("ReadOnlyFiles"));

            // a copy of the coordinator keeps its legacy rights; the approved profile differs only by decisions
            var copy = await CatalogClaimsAsync("CoordinatorCopy");
            Assert.Equal(
                new[] { PAPPermissions.Projects.Create, PAPPermissions.Projects.Reopen, PAPPermissions.Tenants.View, PAPPermissions.Votes.ViewOwn }.Order(),
                copy.Except(StandardRolePermissions.Coordinator).Order());
            Assert.Equal([PAPPermissions.Committee.Comment], StandardRolePermissions.Coordinator.Except(copy));
        }

        [Fact]
        public async Task Report_RunsAfterTheMigration()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "PAP.sln")))
                dir = dir.Parent;
            var report = await File.ReadAllTextAsync(Path.Combine(dir!.FullName, "docs", "maintenance", "P1_role_permissions_report.sql"));

            await MigrateAsync(Migration);

            await ExecuteAsync(report);
        }

        [Fact]
        public void Seed_GivesNewInstallationsTheApprovedSets()
        {
            // catalog v2 only, no legacy permissions
            Assert.Equal(StandardRolePermissions.Requester.Order(), SeedData.Requester.Order());
            Assert.Equal(StandardRolePermissions.Coordinator.Order(), SeedData.Coordinator.Order());
            Assert.Equal(StandardRolePermissions.Voter.Order(), SeedData.Voter.Order());
            Assert.Equal(StandardRolePermissions.Administrator.Order(), SeedData.Administrator.Order());
        }

        [Fact]
        public async Task Down_RestoresThePreviousState()
        {
            var before = await QueryAsync("""SELECT "RoleId" || '|' || "ClaimValue" FROM "PAP"."RoleClaim" ORDER BY 1""");

            await MigrateAsync(Migration);
            await MigrateAsync(Before);

            Assert.Equal(before, await QueryAsync("""SELECT "RoleId" || '|' || "ClaimValue" FROM "PAP"."RoleClaim" ORDER BY 1"""));
            Assert.Empty(await QueryAsync("""SELECT "Name" FROM "PAP"."Role" WHERE "Name" = 'Integration'"""));
            Assert.Equal(["Interface"], await QueryAsync("""SELECT "RoleId" FROM "PAP"."ServicePrincipalRoleTenant" """));
            Assert.Empty(await QueryAsync("""
                SELECT table_name::text FROM information_schema.tables WHERE table_name LIKE '%BeforeCatalogV2'
                """));
        }
    }
}
