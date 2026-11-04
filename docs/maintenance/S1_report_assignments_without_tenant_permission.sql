-- Report before deploying S1 (tenant-exact permission check), read-only.
--
-- After S1 a permission only counts in the tenant of the project. Coordinators and committee
-- members who are assigned to a project but hold the required permission only in ANOTHER tenant
-- lose access. This report lists them, so the assignments or role assignments can be corrected
-- before the deployment.
--
-- Identity and PAP data live in separate databases, therefore two steps:
--
--   Step 1: run query 1 in the IDENTITY database. It returns ONE text value.
--   Step 2: paste that value into query 2 (replace the placeholder line) and run it in the PAP database.
--
-- psql example:
--   psql -d Identity_Core -At -f step1.sql > perms.txt
--   (insert the content of perms.txt into query 2)

-- ============================================================================
-- Query 1 (IDENTITY database): effective permissions per user and tenant
-- ============================================================================
SELECT string_agg(format('(%L, %L, %L)', urt."UserId", urt."TenantId", rc."ClaimValue"), E',\n')
FROM "PAP"."UserRoleTenant" urt
JOIN "PAP"."RoleClaim" rc ON rc."RoleId" = urt."RoleId"
WHERE rc."ClaimType" = 'Permission'
  AND rc."ClaimValue" IN ('Permission.Status.UpdateAll', 'Permission.Votes.Create');

-- ============================================================================
-- Query 2 (PAP database): assignments without the permission in the project tenant
-- ProjectStatus: 1 Draft, 2 Review, 3 InCommittee, further values see ProjectStatus.cs
-- ============================================================================
WITH perms(user_id, tenant_id, permission) AS (
    VALUES
    -- >>> paste the result of query 1 here, e.g. ('user-id', 'tenant-id', 'Permission.Status.UpdateAll') <<<
    (NULL::text, NULL::text, NULL::text)
),
assignments AS (
    SELECT p."ID" AS project_id, p."PublicID", p."Name", p."Tenant", p."Status",
           'Coordinator' AS relation, pe."PrincipalId", pe."Email",
           'Permission.Status.UpdateAll' AS required_permission
    FROM "PAP"."Projects" p
    JOIN "PAP"."Persons" pe ON pe."ID" IN (p."PrimaryCoordinatorID", p."SecondaryCoordinatorID")
    UNION
    SELECT p."ID", p."PublicID", p."Name", p."Tenant", p."Status",
           'CommitteeMember', pe."PrincipalId", pe."Email",
           'Permission.Votes.Create'
    FROM "PAP"."Projects" p
    JOIN "PAP"."Votes" v ON v."Project_ID" = p."ID"
    JOIN "PAP"."Persons" pe ON pe."ID" = v."Person_ID"
)
SELECT a.*
FROM assignments a
WHERE NOT EXISTS (
    SELECT 1 FROM perms
    WHERE perms.user_id = a."PrincipalId"
      AND perms.tenant_id = a."Tenant"
      AND perms.permission = a.required_permission
)
ORDER BY a."Status", a."PublicID", a.relation, a."Email";
