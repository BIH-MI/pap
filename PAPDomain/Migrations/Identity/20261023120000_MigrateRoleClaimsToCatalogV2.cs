using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAP.Domain.Migrations.Identity
{
    /// <summary>
    /// P1-2: grants the permissions of catalog v2 in addition to the existing ones. Legacy claims stay until P5.
    /// Standard roles get exactly their approved set, service principals the new role Integration, all other roles
    /// the catalog permissions that correspond to their legacy permissions without widening them. The values are
    /// frozen here on purpose and must not follow later changes of the catalog in code.
    /// </summary>
    public partial class MigrateRoleClaimsToCatalogV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // state before the migration, restored by Down
            migrationBuilder.Sql("""
                CREATE TABLE "PAP"."RoleClaimBeforeCatalogV2" AS
                    SELECT "Id", "RoleId", "ClaimType", "ClaimValue" FROM "PAP"."RoleClaim";
                CREATE TABLE "PAP"."ServicePrincipalRoleTenantBeforeCatalogV2" AS
                    SELECT "RoleId", "ServicePrincipalId", "TenantId" FROM "PAP"."ServicePrincipalRoleTenant";
                CREATE TABLE "PAP"."RoleBeforeCatalogV2" AS
                    SELECT "Id" FROM "PAP"."Role";
                """);

            // interface role for service principals, assignable only by system administrators (SystemOnly = 3)
            migrationBuilder.Sql("""
                INSERT INTO "PAP"."Role" ("Id", "Name", "NormalizedName", "ConcurrencyStamp", "Description", "AssignmentLevel")
                SELECT gen_random_uuid()::text, 'Integration', 'INTEGRATION', gen_random_uuid()::text, 'Integration', 3
                WHERE NOT EXISTS (SELECT 1 FROM "PAP"."Role" WHERE "NormalizedName" = 'INTEGRATION');

                INSERT INTO "PAP"."ServicePrincipalRoleTenant" ("RoleId", "ServicePrincipalId", "TenantId")
                SELECT DISTINCT r."Id", s."ServicePrincipalId", s."TenantId"
                FROM "PAP"."ServicePrincipalRoleTenant" s
                CROSS JOIN "PAP"."Role" r
                WHERE r."NormalizedName" = 'INTEGRATION'
                  AND NOT EXISTS (
                        SELECT 1 FROM "PAP"."ServicePrincipalRoleTenant" x
                        WHERE x."RoleId" = r."Id" AND x."ServicePrincipalId" = s."ServicePrincipalId" AND x."TenantId" = s."TenantId");
                """);

            // standard roles: exactly the approved set (Katalog_v2_Rollen)
            migrationBuilder.Sql("""
                CREATE TEMP TABLE std(role, permission) ON COMMIT DROP AS
                SELECT * FROM (VALUES
                    ('Requester', 'Permission.Projects.View'),
                    ('Requester', 'Permission.Projects.Create'),
                    ('Requester', 'Permission.Projects.Delete'),
                    ('Requester', 'Permission.Projects.Edit'),
                    ('Requester', 'Permission.Projects.Submit'),
                    ('Requester', 'Permission.Projects.Reopen'),
                    ('Requester', 'Permission.Projects.ViewExternalTransfer'),
                    ('Coordinator', 'Permission.Projects.View'),
                    ('Coordinator', 'Permission.Projects.ListTenant'),
                    ('Coordinator', 'Permission.Projects.Edit'),
                    ('Coordinator', 'Permission.Projects.Submit'),
                    ('Coordinator', 'Permission.Projects.RequestChanges'),
                    ('Coordinator', 'Permission.Projects.BeginVote'),
                    ('Coordinator', 'Permission.Projects.Accept'),
                    ('Coordinator', 'Permission.Projects.Reject'),
                    ('Coordinator', 'Permission.Projects.Complete'),
                    ('Coordinator', 'Permission.Projects.Close'),
                    ('Coordinator', 'Permission.Projects.AssignCoordinators'),
                    ('Coordinator', 'Permission.Projects.RetryExternalTransfer'),
                    ('Coordinator', 'Permission.Projects.ViewExternalTransfer'),
                    ('Coordinator', 'Permission.ProjectAttachments.View'),
                    ('Coordinator', 'Permission.ProjectAttachments.Edit'),
                    ('Coordinator', 'Permission.ProjectInternalComment.View'),
                    ('Coordinator', 'Permission.ProjectInternal.Comment'),
                    ('Coordinator', 'Permission.Timeline.View'),
                    ('Coordinator', 'Permission.TimelineComment.View'),
                    ('Coordinator', 'Permission.Committee.AssignMembers'),
                    ('Coordinator', 'Permission.Committee.ManageLists'),
                    ('Coordinator', 'Permission.Committee.ManageSubstitutes'),
                    ('Coordinator', 'Permission.Committee.SendReminder'),
                    ('Coordinator', 'Permission.Committee.Comment'),
                    ('Coordinator', 'Permission.CommitteeComment.View'),
                    ('Coordinator', 'Permission.Votes.ViewResults'),
                    ('Coordinator', 'Permission.Votes.CastRepresented'),
                    ('Coordinator', 'Permission.Users.View'),
                    ('Coordinator', 'Permission.Users.Create'),
                    ('Coordinator', 'Permission.Users.Approve'),
                    ('Coordinator', 'Permission.Users.AssignRoles'),
                    ('Coordinator', 'Permission.Users.AssignTenants'),
                    ('Voter', 'Permission.Projects.View'),
                    ('Voter', 'Permission.ProjectInternalComment.View'),
                    ('Voter', 'Permission.Timeline.View'),
                    ('Voter', 'Permission.TimelineComment.View'),
                    ('Voter', 'Permission.Committee.Comment'),
                    ('Voter', 'Permission.CommitteeComment.View'),
                    ('Voter', 'Permission.Votes.ViewOwn'),
                    ('Voter', 'Permission.Votes.ViewResults'),
                    ('Voter', 'Permission.Votes.CastOwn'),
                    ('Administrator', 'Permission.Users.View'),
                    ('Administrator', 'Permission.Users.Create'),
                    ('Administrator', 'Permission.Users.Edit'),
                    ('Administrator', 'Permission.Users.Approve'),
                    ('Administrator', 'Permission.Users.AssignRoles'),
                    ('Administrator', 'Permission.Users.AssignTenants'),
                    ('Administrator', 'Permission.Tenants.View'),
                    ('Integration', 'Permission.Integration.Create'),
                    ('Integration', 'Permission.Integration.Submit')
                ) AS v(role, permission);

                -- the production system names the standard roles in German; the committee role "Fakultatives Gremium"
                -- is not a standard role and is mapped by rule below
                INSERT INTO std (role, permission)
                SELECT alias.name, std.permission
                FROM std
                JOIN (VALUES ('Requester', 'Anfragender'), ('Coordinator', 'Koordinator'), ('Voter', 'Gremium')) AS alias(role, name)
                    ON alias.role = std.role;

                INSERT INTO "PAP"."RoleClaim" ("RoleId", "ClaimType", "ClaimValue")
                SELECT r."Id", 'Permission', std.permission
                FROM std
                JOIN "PAP"."Role" r ON r."NormalizedName" = upper(std.role)
                WHERE NOT EXISTS (
                        SELECT 1 FROM "PAP"."RoleClaim" rc
                        WHERE rc."RoleId" = r."Id" AND rc."ClaimType" = 'Permission' AND rc."ClaimValue" = std.permission);

                -- six names are unchanged in catalog v2; a standard role keeps them only if they are in its approved set
                -- (e.g. the coordinator no longer creates projects and no longer sees the tenant list)
                DELETE FROM "PAP"."RoleClaim" rc
                USING "PAP"."Role" r
                WHERE rc."RoleId" = r."Id" AND rc."ClaimType" = 'Permission'
                  AND r."NormalizedName" IN (SELECT DISTINCT upper(role) FROM std)
                  AND rc."ClaimValue" IN ('Permission.Projects.View', 'Permission.Projects.Create', 'Permission.Users.View',
                                          'Permission.Users.Create', 'Permission.Users.Approve', 'Permission.Tenants.View')
                  AND NOT EXISTS (SELECT 1 FROM std WHERE upper(std.role) = r."NormalizedName" AND std.permission = rc."ClaimValue");
                """);

            // other roles (E-2): rule based, without widening; attachments and substitutes only for coordinator like roles
            migrationBuilder.Sql("""
                WITH rule(legacy, permission, scope) AS (VALUES
                    ('Permission.Projects.View', 'Permission.Projects.View', 'all'),
                    ('Permission.Projects.ViewAll', 'Permission.Projects.ListTenant', 'all'),
                    ('Permission.Projects.Create', 'Permission.Projects.Create', 'all'),
                    ('Permission.Projects.Update', 'Permission.Projects.Edit', 'all'),
                    ('Permission.Projects.UpdateAll', 'Permission.Votes.CastRepresented', 'all'),
                    ('Permission.Projects.UpdateAll', 'Permission.ProjectInternal.Comment', 'all'),
                    ('Permission.Projects.UpdateAll', 'Permission.ProjectInternalComment.View', 'all'),
                    ('Permission.Projects.UpdateAll', 'Permission.ProjectAttachments.Edit', 'all'),
                    ('Permission.Projects.UpdateAll', 'Permission.Projects.RetryExternalTransfer', 'all'),
                    ('Permission.Actors.Assign', 'Permission.Projects.AssignCoordinators', 'all'),
                    ('Permission.Actors.Assign', 'Permission.Committee.AssignMembers', 'all'),
                    ('Permission.Actors.Assign', 'Permission.Committee.ManageLists', 'all'),
                    ('Permission.Actors.Assign', 'Permission.Committee.SendReminder', 'all'),
                    ('Permission.Actors.Assign', 'Permission.ProjectInternal.Comment', 'all'),
                    ('Permission.Files.View', 'Permission.Projects.View', 'all'),
                    ('Permission.Files.View', 'Permission.ProjectAttachments.View', 'coordinator'),
                    ('Permission.Files.Create', 'Permission.Projects.Edit', 'all'),
                    ('Permission.Files.Create', 'Permission.ProjectAttachments.Edit', 'coordinator'),
                    ('Permission.Files.Delete', 'Permission.Projects.Edit', 'all'),
                    ('Permission.Files.Delete', 'Permission.ProjectAttachments.Edit', 'coordinator'),
                    ('Permission.Requests.View', 'Permission.Projects.View', 'all'),
                    ('Permission.Requests.Create', 'Permission.Projects.Create', 'all'),
                    ('Permission.Requests.Create', 'Permission.Projects.Edit', 'all'),
                    ('Permission.Requests.Update', 'Permission.Projects.Edit', 'all'),
                    ('Permission.Tenants.View', 'Permission.Tenants.View', 'all'),
                    ('Permission.Tenants.Update', 'Permission.Users.AssignTenants', 'all'),
                    ('Permission.Tenants.UpdateAll', 'Permission.Users.AssignTenants', 'all'),
                    ('Permission.UserRoles.View', 'Permission.Users.View', 'all'),
                    ('Permission.UserRoles.Update', 'Permission.Users.AssignRoles', 'all'),
                    ('Permission.UserRoles.UpdateAll', 'Permission.Users.AssignRoles', 'all'),
                    ('Permission.Users.View', 'Permission.Users.View', 'all'),
                    ('Permission.Users.ViewAll', 'Permission.Users.View', 'all'),
                    ('Permission.Users.Update', 'Permission.Users.Edit', 'all'),
                    ('Permission.Users.Create', 'Permission.Users.Create', 'all'),
                    ('Permission.Users.Approve', 'Permission.Users.Approve', 'all'),
                    ('Permission.TimeLine.View', 'Permission.Timeline.View', 'all'),
                    ('Permission.TimeLineComment.View', 'Permission.TimelineComment.View', 'all'),
                    ('Permission.Votes.View', 'Permission.Votes.ViewOwn', 'all'),
                    ('Permission.Votes.View', 'Permission.CommitteeComment.View', 'all'),
                    ('Permission.Votes.ViewAll', 'Permission.Votes.ViewResults', 'all'),
                    ('Permission.Votes.ViewAll', 'Permission.CommitteeComment.View', 'all'),
                    ('Permission.Votes.ViewAll', 'Permission.Committee.ManageSubstitutes', 'coordinator'),
                    ('Permission.Votes.Create', 'Permission.Votes.CastOwn', 'all'),
                    ('Permission.Votes.Create', 'Permission.Committee.Comment', 'all'),
                    ('Permission.Status.Update', 'Permission.Projects.Submit', 'all'),
                    ('Permission.Status.Update', 'Permission.Projects.Reopen', 'all'),
                    ('Permission.Status.Update', 'Permission.Projects.ViewExternalTransfer', 'all'),
                    ('Permission.Status.UpdateAll', 'Permission.Projects.RequestChanges', 'all'),
                    ('Permission.Status.UpdateAll', 'Permission.Projects.BeginVote', 'all'),
                    ('Permission.Status.UpdateAll', 'Permission.Projects.Accept', 'all'),
                    ('Permission.Status.UpdateAll', 'Permission.Projects.Reject', 'all'),
                    ('Permission.Status.UpdateAll', 'Permission.Projects.Complete', 'all'),
                    ('Permission.Status.UpdateAll', 'Permission.Projects.Close', 'all'),
                    ('Permission.Status.UpdateAll', 'Permission.Projects.Submit', 'all'),
                    ('Permission.Status.UpdateAll', 'Permission.Projects.ViewExternalTransfer', 'all'),
                    ('Permission.Status.UpdateAll', 'Permission.Projects.RetryExternalTransfer', 'all')
                ),
                other AS (
                    SELECT r."Id",
                           EXISTS (SELECT 1 FROM "PAP"."RoleClaim" rc
                                   WHERE rc."RoleId" = r."Id" AND rc."ClaimType" = 'Permission'
                                     AND rc."ClaimValue" IN ('Permission.Status.UpdateAll', 'Permission.Actors.Assign', 'Permission.Projects.UpdateAll')) AS coordinator
                    FROM "PAP"."Role" r
                    WHERE r."NormalizedName" NOT IN ('REQUESTER', 'COORDINATOR', 'VOTER', 'ADMINISTRATOR', 'INTEGRATION',
                                                     'ANFRAGENDER', 'KOORDINATOR', 'GREMIUM')
                )
                INSERT INTO "PAP"."RoleClaim" ("RoleId", "ClaimType", "ClaimValue")
                SELECT DISTINCT other."Id", 'Permission', rule.permission
                FROM other
                JOIN "PAP"."RoleClaim" rc ON rc."RoleId" = other."Id" AND rc."ClaimType" = 'Permission'
                JOIN rule ON rule.legacy = rc."ClaimValue"
                WHERE (rule.scope = 'all' OR other.coordinator)
                  AND NOT EXISTS (
                        SELECT 1 FROM "PAP"."RoleClaim" x
                        WHERE x."RoleId" = other."Id" AND x."ClaimType" = 'Permission' AND x."ClaimValue" = rule.permission);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // back to the state before the migration; changes made afterwards are discarded
            migrationBuilder.Sql("""
                DELETE FROM "PAP"."RoleClaim";
                INSERT INTO "PAP"."RoleClaim" ("Id", "RoleId", "ClaimType", "ClaimValue")
                SELECT b."Id", b."RoleId", b."ClaimType", b."ClaimValue"
                FROM "PAP"."RoleClaimBeforeCatalogV2" b
                WHERE EXISTS (SELECT 1 FROM "PAP"."Role" r WHERE r."Id" = b."RoleId");

                DELETE FROM "PAP"."ServicePrincipalRoleTenant";
                INSERT INTO "PAP"."ServicePrincipalRoleTenant" ("RoleId", "ServicePrincipalId", "TenantId")
                SELECT b."RoleId", b."ServicePrincipalId", b."TenantId"
                FROM "PAP"."ServicePrincipalRoleTenantBeforeCatalogV2" b
                WHERE EXISTS (SELECT 1 FROM "PAP"."Role" r WHERE r."Id" = b."RoleId")
                  AND EXISTS (SELECT 1 FROM "PAP"."ServicePrincipal" s WHERE s."Id" = b."ServicePrincipalId")
                  AND EXISTS (SELECT 1 FROM "PAP"."Tenant" t WHERE t."Id" = b."TenantId");

                DELETE FROM "PAP"."UserRoleTenant"
                WHERE "RoleId" IN (SELECT "Id" FROM "PAP"."Role" WHERE "NormalizedName" = 'INTEGRATION'
                                   AND "Id" NOT IN (SELECT "Id" FROM "PAP"."RoleBeforeCatalogV2"));
                DELETE FROM "PAP"."Role"
                WHERE "NormalizedName" = 'INTEGRATION' AND "Id" NOT IN (SELECT "Id" FROM "PAP"."RoleBeforeCatalogV2");

                DROP TABLE "PAP"."RoleClaimBeforeCatalogV2";
                DROP TABLE "PAP"."ServicePrincipalRoleTenantBeforeCatalogV2";
                DROP TABLE "PAP"."RoleBeforeCatalogV2";
                """);
        }
    }
}
