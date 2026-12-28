-- Report for P5 (remove the legacy permissions), read-only. Run in the IDENTITY database (Identity_Core) BEFORE the
-- migration RemoveLegacyPermissions and keep the result: it is the record of what the migration deletes.
--
--   docker exec -i postgres psql -U <DBUSER> -d Identity_Core < P5_legacy_permissions_report.sql
--
-- Since P1-3 the application checks only the permissions of catalog v2 (41, PAPPermissions.AllPermissions). Role
-- claims of type "Permission" with any other value are legacy and are deleted by the migration, together with the
-- backup tables of the P1 migration (RoleClaimBeforeCatalogV2, ServicePrincipalRoleTenantBeforeCatalogV2,
-- RoleBeforeCatalogV2). Afterwards there is no way back to the legacy model except a database backup.
--
--   Query 1: per role the number of catalog v2 permissions, legacy permissions and other claims
--   Query 2: the legacy permissions per role (what the migration deletes)
--   Query 3: roles with assignments that would have no permission left (expected: no rows)
--   Query 4: permission claims on users (UserClaim) (expected: no rows; the application uses role claims only)
--   Query 5: rows in the backup tables of the P1 migration (deleted with the migration)
--
-- The script ends with ROLLBACK; it changes nothing.

BEGIN;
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

-- Query 1
SELECT r."Name" AS role,
       count(*) FILTER (WHERE c."ClaimType" = 'Permission' AND c."ClaimValue" IN (SELECT permission FROM catalog_v2)) AS catalog_v2,
       count(*) FILTER (WHERE c."ClaimType" = 'Permission' AND c."ClaimValue" NOT IN (SELECT permission FROM catalog_v2)) AS legacy,
       count(*) FILTER (WHERE c."ClaimType" IS DISTINCT FROM 'Permission' AND c."Id" IS NOT NULL) AS other_claims
FROM "PAP"."Role" r
LEFT JOIN "PAP"."RoleClaim" c ON c."RoleId" = r."Id"
GROUP BY r."Name"
ORDER BY r."Name";

-- Query 2
SELECT r."Name" AS role, c."ClaimValue" AS legacy_permission
FROM "PAP"."RoleClaim" c
JOIN "PAP"."Role" r ON r."Id" = c."RoleId"
WHERE c."ClaimType" = 'Permission' AND c."ClaimValue" NOT IN (SELECT permission FROM catalog_v2)
ORDER BY r."Name", c."ClaimValue";

-- Query 3
SELECT r."Name" AS role,
       (SELECT count(*) FROM "PAP"."UserRoleTenant" u WHERE u."RoleId" = r."Id") AS user_assignments,
       (SELECT count(*) FROM "PAP"."ServicePrincipalRoleTenant" s WHERE s."RoleId" = r."Id") AS service_principal_assignments
FROM "PAP"."Role" r
WHERE NOT EXISTS (SELECT 1 FROM "PAP"."RoleClaim" c
                  WHERE c."RoleId" = r."Id" AND c."ClaimType" = 'Permission'
                    AND c."ClaimValue" IN (SELECT permission FROM catalog_v2))
  AND (EXISTS (SELECT 1 FROM "PAP"."UserRoleTenant" u WHERE u."RoleId" = r."Id")
       OR EXISTS (SELECT 1 FROM "PAP"."ServicePrincipalRoleTenant" s WHERE s."RoleId" = r."Id"))
ORDER BY r."Name";

-- Query 4
SELECT u."Email", c."ClaimValue"
FROM "PAP"."UserClaim" c
JOIN "PAP"."User" u ON u."Id" = c."UserId"
WHERE c."ClaimType" = 'Permission'
ORDER BY u."Email", c."ClaimValue";

-- Query 5
SELECT 'RoleClaimBeforeCatalogV2' AS backup_table, count(*) AS rows FROM "PAP"."RoleClaimBeforeCatalogV2"
UNION ALL SELECT 'ServicePrincipalRoleTenantBeforeCatalogV2', count(*) FROM "PAP"."ServicePrincipalRoleTenantBeforeCatalogV2"
UNION ALL SELECT 'RoleBeforeCatalogV2', count(*) FROM "PAP"."RoleBeforeCatalogV2";

ROLLBACK;
