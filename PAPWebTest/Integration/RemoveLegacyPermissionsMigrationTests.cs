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
using PAP.Web.Shared.Authorization;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// P5: the migration RemoveLegacyPermissions deletes the legacy permissions and the backup tables of the P1
    /// migration, keeps the catalog v2 permissions and other role claims, and cannot be reverted.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RemoveLegacyPermissionsMigrationTests(IntegrationFixture fixture) : IAsyncLifetime
    {
        private const string Before = "20261102120000_AddTenantDescription";
        private const string Migration = "20261228120000_RemoveLegacyPermissions";

        private string connectionString = default!;

        public async ValueTask InitializeAsync()
        {
            using var scope = fixture.Factory.Services.CreateScope();
            connectionString = new NpgsqlConnectionStringBuilder(scope.ServiceProvider.GetRequiredService<IdentityContext>().Database.GetConnectionString())
            {
                Database = $"Identity_P5_{Guid.NewGuid():N}"
            }.ConnectionString;

            // the P1 migration on the way creates the backup tables
            await MigrateAsync(Before);

            // a role with legacy and catalog v2 permissions as after P1, plus a claim of another type
            await ExecuteAsync($"""
                INSERT INTO "PAP"."Role" ("Id", "Name", "NormalizedName", "ConcurrencyStamp", "AssignmentLevel")
                    VALUES ('Coordinator', 'Coordinator', 'COORDINATOR', '{Guid.NewGuid()}', 1);
                INSERT INTO "PAP"."RoleClaim" ("RoleId", "ClaimType", "ClaimValue") VALUES
                    ('Coordinator', 'Permission', '{LegacyPermissions.UpdateAllProjects}'),
                    ('Coordinator', 'Permission', '{LegacyPermissions.ViewFiles}'),
                    ('Coordinator', 'Permission', 'Permission.Roles.Update'),
                    ('Coordinator', 'Permission', '{PAPPermissions.Projects.View}'),
                    ('Coordinator', 'Permission', '{PAPPermissions.Projects.Accept}'),
                    ('Coordinator', 'Other', 'kept');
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

        private async Task MigrateAsync(string target)
        {
            await using var context = CreateContext();
            await context.GetService<IMigrator>().MigrateAsync(target);
        }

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

        private Task<List<string>> ClaimsAsync() =>
            QueryAsync("""SELECT "ClaimType" || ':' || "ClaimValue" FROM "PAP"."RoleClaim" WHERE "RoleId" = 'Coordinator' ORDER BY 1""");

        private Task<List<string>> BackupTablesAsync() =>
            QueryAsync("""
                SELECT table_name::text FROM information_schema.tables
                WHERE table_schema = 'PAP' AND table_name LIKE '%BeforeCatalogV2' ORDER BY 1
                """);

        [Fact]
        public async Task LegacyPermissionsAndBackupTables_AreRemoved_CatalogAndOtherClaimsStay()
        {
            Assert.Equal(3, (await BackupTablesAsync()).Count);

            await MigrateAsync(Migration);

            Assert.Equal(
                new[] { "Other:kept", $"Permission:{PAPPermissions.Projects.Accept}", $"Permission:{PAPPermissions.Projects.View}" }.Order(),
                await ClaimsAsync());
            Assert.Empty(await BackupTablesAsync());
        }

        [Fact]
        public async Task CatalogInTheMigration_IsTheCatalogOfTheApplication()
        {
            // the migration keeps exactly the permissions the application checks; a catalog permission added later
            // needs no change here, because it is not deleted (it is only compared at the time of the migration)
            await ExecuteAsync($"""
                INSERT INTO "PAP"."RoleClaim" ("RoleId", "ClaimType", "ClaimValue")
                SELECT 'Coordinator', 'Permission', p FROM unnest(ARRAY['{string.Join("','", PAPPermissions.AllPermissions)}']) AS p
                ON CONFLICT DO NOTHING;
                """);

            await MigrateAsync(Migration);

            var kept = (await ClaimsAsync()).Where(c => c.StartsWith("Permission:")).Select(c => c["Permission:".Length..]).Distinct().Order();
            Assert.Equal(PAPPermissions.AllPermissions.Order(), kept);
        }

        [Fact]
        public async Task Down_IsRefused()
        {
            await MigrateAsync(Migration);

            await Assert.ThrowsAsync<NotSupportedException>(() => MigrateAsync(Before));
        }
    }
}
