-- Report for P1 (permission catalog v2), read-only. Run in the IDENTITY database AFTER the migration
-- MigrateRoleClaimsToCatalogV2, e.g. on a restored copy of production, and approve the result before deploying.
--
-- The migration only adds catalog v2 permissions; the legacy permissions stay until P5. After P1-3 the application
-- checks catalog v2 only, so the catalog v2 columns below are what users will be able to do.
--
--   Query 1: per role the permissions before (legacy) and the catalog v2 permissions after the migration
--   Query 2: roles that have users or service principals but no catalog v2 permission (they would lose all rights)
--   Query 3: effective catalog v2 permissions per user and tenant
--   Query 4: roles of service principals per tenant (interface role Integration)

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
    ('Permission.Tenants.View')
ON CONFLICT DO NOTHING;

-- ============================================================================
-- Query 1: permissions per role, before and after
-- ============================================================================
SELECT r."Name" AS role,
       (SELECT string_agg(replace(b."ClaimValue", 'Permission.', ''), ', ' ORDER BY b."ClaimValue")
          FROM "PAP"."RoleClaimBeforeCatalogV2" b
         WHERE b."RoleId" = r."Id" AND b."ClaimType" = 'Permission') AS before_legacy,
       (SELECT string_agg(replace(rc."ClaimValue", 'Permission.', ''), ', ' ORDER BY rc."ClaimValue")
          FROM "PAP"."RoleClaim" rc JOIN catalog_v2 c ON c.permission = rc."ClaimValue"
         WHERE rc."RoleId" = r."Id" AND rc."ClaimType" = 'Permission') AS after_catalog_v2
FROM "PAP"."Role" r
ORDER BY r."Name";

-- ============================================================================
-- Query 2: assigned roles without any catalog v2 permission
-- ============================================================================
SELECT r."Name" AS role,
       (SELECT count(*) FROM "PAP"."UserRoleTenant" urt WHERE urt."RoleId" = r."Id") AS user_assignments,
       (SELECT count(*) FROM "PAP"."ServicePrincipalRoleTenant" s WHERE s."RoleId" = r."Id") AS service_principal_assignments
FROM "PAP"."Role" r
WHERE (EXISTS (SELECT 1 FROM "PAP"."UserRoleTenant" urt WHERE urt."RoleId" = r."Id")
       OR EXISTS (SELECT 1 FROM "PAP"."ServicePrincipalRoleTenant" s WHERE s."RoleId" = r."Id"))
  AND NOT EXISTS (SELECT 1 FROM "PAP"."RoleClaim" rc JOIN catalog_v2 c ON c.permission = rc."ClaimValue"
                  WHERE rc."RoleId" = r."Id" AND rc."ClaimType" = 'Permission')
ORDER BY r."Name";

-- ============================================================================
-- Query 3: effective catalog v2 permissions per user and tenant
-- ============================================================================
SELECT u."Email" AS user_email,
       t."Name" AS tenant,
       string_agg(DISTINCT r."Name", ', ') AS roles,
       string_agg(DISTINCT replace(rc."ClaimValue", 'Permission.', ''), ', ') AS catalog_v2_permissions
FROM "PAP"."UserRoleTenant" urt
JOIN "PAP"."User" u ON u."Id" = urt."UserId"
JOIN "PAP"."Tenant" t ON t."Id" = urt."TenantId"
JOIN "PAP"."Role" r ON r."Id" = urt."RoleId"
LEFT JOIN "PAP"."RoleClaim" rc ON rc."RoleId" = r."Id" AND rc."ClaimType" = 'Permission'
     AND rc."ClaimValue" IN (SELECT permission FROM catalog_v2)
GROUP BY u."Email", t."Name"
ORDER BY u."Email", t."Name";

-- ============================================================================
-- Query 4: service principals and their roles per tenant
-- ============================================================================
SELECT sp."DisplayName" AS service_principal, sp."IsActive", t."Name" AS tenant,
       string_agg(r."Name", ', ' ORDER BY r."Name") AS roles
FROM "PAP"."ServicePrincipalRoleTenant" s
JOIN "PAP"."ServicePrincipal" sp ON sp."Id" = s."ServicePrincipalId"
JOIN "PAP"."Tenant" t ON t."Id" = s."TenantId"
JOIN "PAP"."Role" r ON r."Id" = s."RoleId"
GROUP BY sp."DisplayName", sp."IsActive", t."Name"
ORDER BY sp."DisplayName", t."Name";

ROLLBACK;
