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

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAP.Domain.Migrations.Identity
{
    /// <summary>
    /// P5: removes the legacy permissions. Since P1-3 the application checks only the 41 permissions of catalog v2;
    /// role claims of type "Permission" with any other value are deleted, together with the backup tables of
    /// MigrateRoleClaimsToCatalogV2. The catalog is frozen here on purpose and must not follow later changes in code.
    /// There is no way back: Down refuses, because the backup tables are gone and the Down of the P1 migration would
    /// restore an empty role claim table. Roll back with a database backup instead.
    /// Report of what is deleted: docs/maintenance/P5_legacy_permissions_report.sql.
    /// </summary>
    public partial class RemoveLegacyPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE TEMP TABLE catalog_v2(permission text PRIMARY KEY) ON COMMIT DROP;
                INSERT INTO catalog_v2 VALUES
                    ('Permission.Projects.View'),
                    ('Permission.Projects.ListTenant'),
                    ('Permission.Projects.Create'),
                    ('Permission.Projects.Delete'),
                    ('Permission.Projects.Edit'),
                    ('Permission.Projects.Submit'),
                    ('Permission.Projects.RequestChanges'),
                    ('Permission.Projects.BeginVote'),
                    ('Permission.Projects.Accept'),
                    ('Permission.Projects.Reject'),
                    ('Permission.Projects.Complete'),
                    ('Permission.Projects.Close'),
                    ('Permission.Projects.Reopen'),
                    ('Permission.Projects.AssignCoordinators'),
                    ('Permission.Projects.RetryExternalTransfer'),
                    ('Permission.Projects.ViewExternalTransfer'),
                    ('Permission.Integration.Create'),
                    ('Permission.Integration.Submit'),
                    ('Permission.ProjectAttachments.View'),
                    ('Permission.ProjectAttachments.Edit'),
                    ('Permission.ProjectInternalComment.View'),
                    ('Permission.ProjectInternal.Comment'),
                    ('Permission.Timeline.View'),
                    ('Permission.TimelineComment.View'),
                    ('Permission.Committee.AssignMembers'),
                    ('Permission.Committee.ManageLists'),
                    ('Permission.Committee.ManageSubstitutes'),
                    ('Permission.Committee.SendReminder'),
                    ('Permission.Committee.Comment'),
                    ('Permission.CommitteeComment.View'),
                    ('Permission.Votes.ViewOwn'),
                    ('Permission.Votes.ViewResults'),
                    ('Permission.Votes.CastOwn'),
                    ('Permission.Votes.CastRepresented'),
                    ('Permission.Users.View'),
                    ('Permission.Users.Create'),
                    ('Permission.Users.Edit'),
                    ('Permission.Users.Approve'),
                    ('Permission.Users.AssignRoles'),
                    ('Permission.Users.AssignTenants'),
                    ('Permission.Tenants.View');

                DELETE FROM "PAP"."RoleClaim"
                WHERE "ClaimType" = 'Permission'
                  AND "ClaimValue" NOT IN (SELECT permission FROM catalog_v2);

                DROP TABLE IF EXISTS "PAP"."RoleClaimBeforeCatalogV2";
                DROP TABLE IF EXISTS "PAP"."ServicePrincipalRoleTenantBeforeCatalogV2";
                DROP TABLE IF EXISTS "PAP"."RoleBeforeCatalogV2";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException(
                "RemoveLegacyPermissions cannot be reverted: the legacy permissions and the backup tables of the P1 migration are deleted. Restore a database backup instead.");
        }
    }
}
