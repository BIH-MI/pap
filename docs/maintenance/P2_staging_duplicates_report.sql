-- Report for P2 (unique staged proposal), read-only. Run in the STAGING database (Staging_Core) BEFORE deploying the
-- migration UniqueStagingProposalPerSource; it creates a unique index on (TenantId, SourceSystem, ExternalRequestId)
-- and fails if a proposal was staged more than once.
--
--   docker exec -i postgres psql -U <DBUSER> -d Staging_Core < P2_staging_duplicates_report.sql
--
--   Query 1: proposals staged more than once (expected: no rows)
--   Query 2: the staged rows of these proposals, to decide which one to keep
--
-- If query 1 returns rows: keep the row that has a PapProjectId (the one imported into PAP), or else the oldest one,
-- and delete the others (their files are deleted with them, ON DELETE CASCADE). Example, after checking query 2:
--   DELETE FROM "PAP"."StagingProposal" WHERE "Id" = '<id of the duplicate>';

-- Query 1
SELECT "TenantId", "SourceSystem", "ExternalRequestId", count(*) AS staged
FROM "PAP"."StagingProposal"
GROUP BY "TenantId", "SourceSystem", "ExternalRequestId"
HAVING count(*) > 1
ORDER BY staged DESC, "ExternalRequestId";

-- Query 2
SELECT p."ExternalRequestId", p."Id", p."Status", p."PapProjectId", p."ReceivedAtUtc", p."ProcessedAtUtc",
       (SELECT count(*) FROM "PAP"."StagingProposalFile" f WHERE f."ProposalId" = p."Id") AS files
FROM "PAP"."StagingProposal" p
WHERE ("TenantId", "SourceSystem", "ExternalRequestId") IN (
    SELECT "TenantId", "SourceSystem", "ExternalRequestId"
    FROM "PAP"."StagingProposal"
    GROUP BY "TenantId", "SourceSystem", "ExternalRequestId"
    HAVING count(*) > 1)
ORDER BY p."ExternalRequestId", p."ReceivedAtUtc";
