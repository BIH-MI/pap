-- Report before deploying S1 (tenant-exact permission check), read-only.
--
-- After S1 a permission only counts in the tenant of the project. Coordinators and committee
-- members who are assigned to a project but hold the required permission only in ANOTHER tenant
-- lose access. This report lists them, so the assignments or role assignments can be corrected
-- before the deployment.
--
-- Identity and PAP data live in separate databases. Run this script as a whole in the PAP
-- database (e.g. PAP_Core) with the database superuser (POSTGRES_USER of the container). It reads
-- the identity database through dblink inside a transaction that is rolled back, so nothing
-- (not even the extension) stays in the database.
--
--   docker exec -i postgres psql -U <DBUSER> -d PAP_Core < S1_report_assignments_without_tenant_permission.sql
--
-- If the identity database has another name than Identity_Core, change it in the dblink call.
-- ProjectStatus: 1 Draft, 2 Review, 3 InCommittee, 4 Rejected, 5 Approved, 6 Completed, 7 Closed
--
-- Result: one row per affected assignment, followed by a summary row (relation = 'SUMMARY')
-- with the number of permissions read, assignments checked and assignments affected.
-- Only the summary row means: no assignment is affected.
-- DBeaver: run the whole script with "Execute script" (Alt+X); the result is in the tab of the
-- SELECT statement, not in the tab of ROLLBACK.

BEGIN;

CREATE EXTENSION IF NOT EXISTS dblink;

WITH perms AS (
    SELECT *
    FROM dblink(
        'dbname=Identity_Core user=' || current_user,
        $identity$
            SELECT urt."UserId", urt."TenantId", rc."ClaimValue"
            FROM "PAP"."UserRoleTenant" urt
            JOIN "PAP"."RoleClaim" rc ON rc."RoleId" = urt."RoleId"
            WHERE rc."ClaimType" = 'Permission'
              AND rc."ClaimValue" IN ('Permission.Status.UpdateAll', 'Permission.Votes.Create')
        $identity$
    ) AS t(user_id text, tenant_id text, permission text)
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
),
affected AS (
    SELECT a.*
    FROM assignments a
    WHERE NOT EXISTS (
        SELECT 1 FROM perms
        WHERE perms.user_id = a."PrincipalId"
          AND perms.tenant_id = a."Tenant"
          AND perms.permission = a.required_permission
    )
)
SELECT project_id, "PublicID", "Name", "Tenant", "Status", relation, "PrincipalId", "Email", required_permission
FROM (
    SELECT 0 AS sort, f.* FROM affected f
    UNION ALL
    SELECT 1, NULL, NULL,
           format('permissions read: %s, assignments checked: %s, affected: %s',
                  (SELECT count(*) FROM perms), (SELECT count(*) FROM assignments), (SELECT count(*) FROM affected)),
           NULL, NULL, 'SUMMARY', NULL, NULL, NULL
) result
ORDER BY sort, "Status", "PublicID", relation, "Email";

ROLLBACK;
