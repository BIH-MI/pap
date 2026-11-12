-- Assigns the new file types to files of projects that were imported from FDPG before the release with
-- FileType.ProposalPdf (5), FeasibilityQuery (6) and DataRequestDescription (7). Until then the import stored
-- these files as ProjectDescription (0).
--
-- The rules are the ones of PAPWeb/Shared/Files/ImportedFileClassifier.cs; "first" means the earliest file by
-- CreatedAtUtc, then by file name:
--   ProposalPdf            first file of category PROPOSAL_PDF (1)
--   FeasibilityQuery       first file of category FEASIBILITY_QUERY (2), otherwise the first JSON file
--                          (not the proposal PDF, not an ethics vote)
--   DataRequestDescription first Excel file of category GENERAL_APPENDIX (4)
--
-- Staging and PAP data live in separate databases. Run this script as a whole in the PAP database (PAP_Core) with
-- the database superuser (POSTGRES_USER of the container). It reads the staging database through dblink.
--
--   docker exec -i postgres psql -U <DBUSER> -d PAP_Core < F_imported_file_types.sql
--
-- If the staging database has another name than Staging_Core, change it in the dblink call.
--
-- A staging file is matched to a PAP file by project, file name and size. Only PAP files of type
-- ProjectDescription (0) are changed, and a project that already has a file of the new type keeps it. Running the
-- script again changes nothing.
--
-- DRY RUN BY DEFAULT: the script ends with ROLLBACK, so nothing is changed and the dblink extension does not stay.
-- Check the report, then replace ROLLBACK by COMMIT at the end and run it again. After a COMMIT the dblink
-- extension stays in the PAP database; if it was not there before, remove it with: DROP EXTENSION dblink;
--
-- Result: one row per changed file, followed by a summary row (file_name = 'SUMMARY') with the number of files per
-- new type. Only the summary row with zeros means: nothing to change.

BEGIN;

CREATE EXTENSION IF NOT EXISTS dblink;

CREATE TEMP TABLE imported_file_types ON COMMIT DROP AS
WITH candidates AS (
    SELECT *
    FROM dblink(
        'dbname=Staging_Core user=' || current_user,
        $staging$
            WITH f AS (
                SELECT p."PapProjectId" AS project_id,
                       sf."Id", sf."ProposalId", sf."FileName", sf."FileSize", sf."FileCategory",
                       row_number() OVER (PARTITION BY sf."ProposalId"
                                          ORDER BY sf."CreatedAtUtc", sf."FileName" COLLATE "C") AS pos,
                       (sf."FileName" ILIKE '%.json' OR sf."ContentType" ILIKE '%json%') AS is_json,
                       (sf."FileName" ~* '\.(xlsx|xlsm|xls)$'
                           OR sf."ContentType" ILIKE '%spreadsheetml%'
                           OR sf."ContentType" ILIKE '%ms-excel%') AS is_excel
                FROM "PAP"."StagingProposalFile" sf
                JOIN "PAP"."StagingProposal" p ON p."Id" = sf."ProposalId"
                WHERE p."PapProjectId" IS NOT NULL
            ),
            pdf AS (
                SELECT DISTINCT ON ("ProposalId") "ProposalId", "Id"
                FROM f
                WHERE "FileCategory" = 1
                ORDER BY "ProposalId", pos
            ),
            feasibility AS (
                -- the category wins, otherwise the first JSON file
                SELECT DISTINCT ON (f."ProposalId") f."ProposalId", f."Id"
                FROM f
                LEFT JOIN pdf ON pdf."Id" = f."Id"
                WHERE f."FileCategory" = 2
                   OR (f.is_json AND f."FileCategory" <> 3 AND pdf."Id" IS NULL)
                ORDER BY f."ProposalId", (f."FileCategory" = 2) DESC, f.pos
            ),
            description AS (
                SELECT DISTINCT ON (f."ProposalId") f."ProposalId", f."Id"
                FROM f
                LEFT JOIN feasibility fe ON fe."Id" = f."Id"
                WHERE f."FileCategory" = 4 AND f.is_excel AND fe."Id" IS NULL
                ORDER BY f."ProposalId", f.pos
            )
            SELECT f.project_id, f."FileName", f."FileSize",
                   CASE WHEN pdf."Id" IS NOT NULL THEN 5
                        WHEN fe."Id" IS NOT NULL THEN 6
                        ELSE 7 END AS new_type
            FROM f
            LEFT JOIN pdf ON pdf."Id" = f."Id"
            LEFT JOIN feasibility fe ON fe."Id" = f."Id"
            LEFT JOIN description d ON d."Id" = f."Id"
            WHERE pdf."Id" IS NOT NULL OR fe."Id" IS NOT NULL OR d."Id" IS NOT NULL
        $staging$
    ) AS t(project_id integer, file_name text, file_size bigint, new_type smallint)
),
matched AS (
    -- each PAP file at most once
    SELECT DISTINCT ON (pf."ID")
           pf."ID" AS file_id, pf."ProjectID" AS project_id, pf."FileName" AS file_name, c.new_type
    FROM "PAP"."Files" pf
    JOIN candidates c
      ON c.project_id = pf."ProjectID"
     AND c.file_name = pf."FileName"
     AND c.file_size = octet_length(pf."Content")
    WHERE pf."FileType" = 0
    ORDER BY pf."ID", c.new_type
)
-- each new type at most once per project, and only if the project does not have it yet
SELECT DISTINCT ON (m.project_id, m.new_type) m.*
FROM matched m
WHERE NOT EXISTS (
    SELECT 1 FROM "PAP"."Files" x WHERE x."ProjectID" = m.project_id AND x."FileType" = m.new_type
)
ORDER BY m.project_id, m.new_type, m.file_id;

UPDATE "PAP"."Files" pf
SET "FileType" = t.new_type
FROM imported_file_types t
WHERE pf."ID" = t.file_id
  AND pf."FileType" = 0;

SELECT r.project_id, r.public_id, r.file_id, r.file_name, r.new_type
FROM (
    SELECT t.project_id, p."PublicID" AS public_id, t.file_id, t.file_name,
           CASE t.new_type WHEN 5 THEN 'ProposalPdf' WHEN 6 THEN 'FeasibilityQuery' ELSE 'DataRequestDescription' END AS new_type,
           0 AS sort
    FROM imported_file_types t
    JOIN "PAP"."Projects" p ON p."ID" = t.project_id
    UNION ALL
    SELECT NULL, NULL, NULL, 'SUMMARY',
           format('ProposalPdf: %s, FeasibilityQuery: %s, DataRequestDescription: %s',
                  count(*) FILTER (WHERE new_type = 5),
                  count(*) FILTER (WHERE new_type = 6),
                  count(*) FILTER (WHERE new_type = 7)),
           1
    FROM imported_file_types
) r
ORDER BY r.sort, r.project_id, r.file_id;

rollback;
