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

using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.Staging;

namespace PAP.Web.Shared.Files
{
    /// <summary>
    /// Assigns the PAP file type to the files of an FDPG proposal. "First" means the earliest file by creation time,
    /// then by file name. The same rules are used by docs/maintenance/F_imported_file_types.sql for existing data.
    /// <list type="bullet">
    /// <item>ProposalPdf: the first file of category PROPOSAL_PDF.</item>
    /// <item>FeasibilityQuery: the first file of category FEASIBILITY_QUERY, otherwise the first JSON file.</item>
    /// <item>DataRequestDescription: the first Excel file of category GENERAL_APPENDIX.</item>
    /// <item>ETHIC_VOTE becomes EthicsCommittee, every other file ProjectDescription.</item>
    /// </list>
    /// </summary>
    public static class ImportedFileClassifier
    {
        private static readonly string[] ExcelExtensions = [".xlsx", ".xlsm", ".xls"];

        public static IReadOnlyDictionary<StagingProposalFile, FileType> Classify(IEnumerable<StagingProposalFile> files)
        {
            var ordered = files
                .OrderBy(f => f.CreatedAtUtc)
                .ThenBy(f => f.FileName, StringComparer.Ordinal)
                .ToList();

            var result = ordered.ToDictionary(
                f => f,
                f => f.FileCategory == StagingFileCategory.EthicsVote ? FileType.EthicsCommittee : FileType.ProjectDescription);

            var pdf = ordered.FirstOrDefault(f => f.FileCategory == StagingFileCategory.ProposalPdf);
            if (pdf is not null)
                result[pdf] = FileType.ProposalPdf;

            var feasibility = ordered.FirstOrDefault(f => f.FileCategory == StagingFileCategory.FeasibilityQuery)
                ?? ordered.FirstOrDefault(f => f != pdf && f.FileCategory != StagingFileCategory.EthicsVote && IsJson(f));
            if (feasibility is not null)
                result[feasibility] = FileType.FeasibilityQuery;

            var description = ordered.FirstOrDefault(f => f.FileCategory == StagingFileCategory.GeneralAppendix
                && f != feasibility && IsExcel(f));
            if (description is not null)
                result[description] = FileType.DataRequestDescription;

            return result;
        }

        public static bool IsJson(StagingProposalFile file) =>
            file.FileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            || (file.ContentType?.Contains("json", StringComparison.OrdinalIgnoreCase) ?? false);

        public static bool IsExcel(StagingProposalFile file) =>
            ExcelExtensions.Any(e => file.FileName.EndsWith(e, StringComparison.OrdinalIgnoreCase))
            || (file.ContentType?.Contains("spreadsheetml", StringComparison.OrdinalIgnoreCase) ?? false)
            || (file.ContentType?.Contains("ms-excel", StringComparison.OrdinalIgnoreCase) ?? false);
    }
}
