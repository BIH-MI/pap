-- Cleanup before/with deploying S6: delete accounts that were never approved.
--
-- Until S6, external self registrations received the standard requester role in all tenants
-- before approval. Decision (F20): existing, never approved accounts may be deleted; they
-- register again. Accounts with an administrative role are excluded.
--
-- Identity and PAP data live in separate databases, therefore three steps. The script does
-- NOT run automatically. Each delete runs in a transaction that is ROLLED BACK unless you
-- replace ROLLBACK by COMMIT after checking the counts.
--
--   Step 1 (IDENTITY database): list the accounts and copy the id list.
--   Step 2 (PAP database):      delete their persons, if the persons are not referenced.
--   Step 3 (IDENTITY database): delete the accounts.

-- ============================================================================
-- Step 1 (IDENTITY database): never approved accounts without administrative role
-- ============================================================================
SELECT u."Id", u."Email", u."LockoutEnd"
FROM "PAP"."User" u
WHERE NOT u."IsApproved"
  AND NOT EXISTS (
      SELECT 1
      FROM "PAP"."UserRoleTenant" urt
      JOIN "PAP"."RoleClaim" rc ON rc."RoleId" = urt."RoleId"
      WHERE urt."UserId" = u."Id"
        AND rc."ClaimType" = 'Permission'
        AND rc."ClaimValue" = 'Permission.UserRoles.UpdateAll')
ORDER BY u."Email";

-- id list for steps 2 and 3, one text value:
SELECT string_agg(format('%L', u."Id"), ', ')
FROM "PAP"."User" u
WHERE NOT u."IsApproved"
  AND NOT EXISTS (
      SELECT 1
      FROM "PAP"."UserRoleTenant" urt
      JOIN "PAP"."RoleClaim" rc ON rc."RoleId" = urt."RoleId"
      WHERE urt."UserId" = u."Id"
        AND rc."ClaimType" = 'Permission'
        AND rc."ClaimValue" = 'Permission.UserRoles.UpdateAll');

-- ============================================================================
-- Step 2 (PAP database): persons of these accounts
-- Replace the placeholder in both statements with the id list from step 1.
-- ============================================================================

-- 2a: persons that are still referenced are NOT deleted; check this list first
SELECT pe."ID", pe."Email", pe."PrincipalId"
FROM "PAP"."Persons" pe
WHERE pe."PrincipalId" IN ('placeholder-user-id')
  AND (   EXISTS (SELECT 1 FROM "PAP"."Projects" p WHERE pe."ID" IN (p."RequesterID", p."PrimaryCoordinatorID", p."SecondaryCoordinatorID"))
       OR EXISTS (SELECT 1 FROM "PAP"."Votes" v WHERE v."Person_ID" = pe."ID")
       OR EXISTS (SELECT 1 FROM "PAP"."Files" f WHERE f."UploaderPersonID" = pe."ID")
       OR EXISTS (SELECT 1 FROM "PAP"."ProjectTimeline" t WHERE t."PersonID" = pe."ID")
       OR EXISTS (SELECT 1 FROM "PAP"."CommitteeComments" c WHERE c."AuthorID" = pe."ID")
       OR EXISTS (SELECT 1 FROM "PAP"."Reminder" r WHERE r."Person_ID" = pe."ID"));

-- 2b: delete the unreferenced persons (labels and list memberships are removed with them)
BEGIN;
DELETE FROM "PAP"."PersonLabels" l
USING "PAP"."Persons" pe
WHERE l."PersonID" = pe."ID" AND pe."PrincipalId" IN ('placeholder-user-id');
DELETE FROM "PAP"."PersonPersonList" m
USING "PAP"."Persons" pe
WHERE m."MembersID" = pe."ID" AND pe."PrincipalId" IN ('placeholder-user-id');
DELETE FROM "PAP"."Persons" pe
WHERE pe."PrincipalId" IN ('placeholder-user-id')
  AND NOT EXISTS (SELECT 1 FROM "PAP"."Projects" p WHERE pe."ID" IN (p."RequesterID", p."PrimaryCoordinatorID", p."SecondaryCoordinatorID"))
  AND NOT EXISTS (SELECT 1 FROM "PAP"."Votes" v WHERE v."Person_ID" = pe."ID")
  AND NOT EXISTS (SELECT 1 FROM "PAP"."Files" f WHERE f."UploaderPersonID" = pe."ID")
  AND NOT EXISTS (SELECT 1 FROM "PAP"."ProjectTimeline" t WHERE t."PersonID" = pe."ID")
  AND NOT EXISTS (SELECT 1 FROM "PAP"."CommitteeComments" c WHERE c."AuthorID" = pe."ID")
  AND NOT EXISTS (SELECT 1 FROM "PAP"."Reminder" r WHERE r."Person_ID" = pe."ID");
-- check the reported row counts, then replace ROLLBACK by COMMIT
ROLLBACK;

-- ============================================================================
-- Step 3 (IDENTITY database): delete the accounts
-- Only for accounts whose person was deleted in step 2 (or that have none).
-- Role assignments, claims, logins, tokens and previous passwords are removed by cascade.
-- ============================================================================
BEGIN;
DELETE FROM "PAP"."User" u
WHERE u."Id" IN ('placeholder-user-id')
  AND NOT u."IsApproved";
-- check the reported row count, then replace ROLLBACK by COMMIT
ROLLBACK;
