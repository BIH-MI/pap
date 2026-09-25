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

using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Migrations.Identity;
using PAP.Web.Controllers;
using PAP.Web.Test.Shared.Permission;

namespace PAP.Web.Test
{
    public class RemovalMigrationTests
    {
        [Fact]
        public void PapMigrations_GenerateFreshAndUpgradeScriptsWithConsistentModel()
        {
            using var context = new PAPContext(new DbContextOptionsBuilder<PAPContext>()
                .UseNpgsql("Host=localhost;Database=unused;Username=unused").Options, new MyAccessor());
            var migrator = context.GetService<IMigrator>();
            var upgrade = migrator.GenerateScript("20260428094434_PetNameCanBeNull");
            Assert.Contains("DROP TABLE \"PAP\".\"DataAbstractions\";", upgrade);
            Assert.Contains("DROP TABLE \"PAP\".\"MaterialAbstractions\";", upgrade);
            Assert.DoesNotContain("DROP TABLE \"PAP\".\"Projects\"", upgrade);
            var fresh = migrator.GenerateScript();
            Assert.Contains("CREATE TABLE \"PAP\".\"Projects\"", fresh);
            Assert.Contains("DROP TABLE \"PAP\".\"DataAbstractions\"", fresh);
            Assert.False(context.Database.HasPendingModelChanges());
            Assert.DoesNotContain("Abstraction", context.Database.GenerateCreateScript());
        }

        [Fact]
        public void IdentityMigrations_GenerateFreshAndUpgradeScriptsWithConsistentModel()
        {
            using var context = new IdentityContext(new DbContextOptionsBuilder<IdentityContext>()
                .UseNpgsql("Host=localhost;Database=unused;Username=unused").Options, new MyAccessor());
            var migrator = context.GetService<IMigrator>();
            Assert.Contains("DELETE FROM \"PAP\".\"RoleClaim\"", migrator.GenerateScript("20260312094957_ServicePrincipalAdded"));
            Assert.Contains("DELETE FROM \"PAP\".\"UserClaim\"", migrator.GenerateScript());
            Assert.False(context.Database.HasPendingModelChanges());
        }

        [Fact]
        public void PermissionCleanup_RemovesOnlyObsoletePermissionClaims()
        {
            // Execute the actual migration SQL against equivalent tables, without requiring a live server.
            using var connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                ATTACH DATABASE ':memory:' AS "PAP";
                CREATE TABLE "PAP"."RoleClaim" ("ClaimType" TEXT, "ClaimValue" TEXT);
                CREATE TABLE "PAP"."UserClaim" ("ClaimType" TEXT, "ClaimValue" TEXT);
                INSERT INTO "PAP"."RoleClaim" VALUES
                    ('Permission', 'Permission.Abstractions.Create'),
                    ('Permission', 'Permission.Abstractions.View'),
                    ('Permission', 'Permission.Abstractions.Delete'),
                    ('Permission', 'Permission.Requests.Create'),
                    ('Other', 'Permission.Abstractions.Create');
                INSERT INTO "PAP"."UserClaim" SELECT * FROM "PAP"."RoleClaim";
                """;
            command.ExecuteNonQuery();
            foreach (var operation in new RemoveAbstractionPermissions().UpOperations.Cast<SqlOperation>())
            {
                command.CommandText = operation.Sql;
                command.ExecuteNonQuery();
            }
            foreach (var table in new[] { "RoleClaim", "UserClaim" })
            {
                command.CommandText = $"SELECT COUNT(*) FROM \"PAP\".\"{table}\";";
                Assert.Equal(2L, command.ExecuteScalar());
                command.CommandText = $"SELECT COUNT(*) FROM \"PAP\".\"{table}\" WHERE \"ClaimType\" = 'Permission' AND \"ClaimValue\" = 'Permission.Requests.Create';";
                Assert.Equal(1L, command.ExecuteScalar());
            }
        }

        [Fact]
        public void MvcActions_KeepRequestCreationWithoutDeliveryEndpoints()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddControllersWithViews().AddApplicationPart(typeof(ProjectController).Assembly);
            using var provider = services.BuildServiceProvider();
            var actions = provider.GetRequiredService<IActionDescriptorCollectionProvider>().ActionDescriptors.Items
                .OfType<ControllerActionDescriptor>().ToList();
            Assert.DoesNotContain(actions, a => a.ActionName.Contains("Abstraction", StringComparison.OrdinalIgnoreCase));
            foreach (var controller in new[] { "Biobank", "DIZ", "BiobankDIZ" })
                Assert.Contains(actions, a => a.ControllerName == controller && a.ActionName == "Create");
        }
    }
}
