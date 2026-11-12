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
using PAP.Web.Shared.Files;

namespace PAP.Web.Test.Shared
{
    /// <summary>Files of an FDPG proposal get their PAP file type on import.</summary>
    public class ImportedFileClassifierTests
    {
        private static readonly DateTimeOffset T0 = new(2026, 11, 12, 8, 0, 0, TimeSpan.Zero);

        private static StagingProposalFile File(string name, StagingFileCategory category, int minute = 0, string? contentType = null) => new()
        {
            FileName = name,
            FileCategory = category,
            ContentType = contentType ?? "application/octet-stream",
            CreatedAtUtc = T0.AddMinutes(minute),
            Content = [],
        };

        private static Dictionary<string, FileType> Classify(params StagingProposalFile[] files) =>
            ImportedFileClassifier.Classify(files).ToDictionary(x => x.Key.FileName, x => x.Value);

        [Fact]
        public void TypicalProposal_GetsTheThreeTypes()
        {
            var types = Classify(
                File("antrag.pdf", StagingFileCategory.ProposalPdf),
                File("query.json", StagingFileCategory.FeasibilityQuery),
                File("daten.xlsx", StagingFileCategory.GeneralAppendix),
                File("anhang.pdf", StagingFileCategory.GeneralAppendix),
                File("votum.pdf", StagingFileCategory.EthicsVote),
                File("vertrag.pdf", StagingFileCategory.ContractDraft),
                File("x.bin", StagingFileCategory.Unknown));

            Assert.Equal(FileType.ProposalPdf, types["antrag.pdf"]);
            Assert.Equal(FileType.FeasibilityQuery, types["query.json"]);
            Assert.Equal(FileType.DataRequestDescription, types["daten.xlsx"]);
            Assert.Equal(FileType.ProjectDescription, types["anhang.pdf"]);
            Assert.Equal(FileType.EthicsCommittee, types["votum.pdf"]);
            Assert.Equal(FileType.ProjectDescription, types["vertrag.pdf"]);
            Assert.Equal(FileType.ProjectDescription, types["x.bin"]);
        }

        [Fact]
        public void OnlyTheFirstCandidate_GetsATypedFileType()
        {
            var types = Classify(
                File("antrag-2.pdf", StagingFileCategory.ProposalPdf, minute: 2),
                File("antrag-1.pdf", StagingFileCategory.ProposalPdf, minute: 1),
                File("b.xlsx", StagingFileCategory.GeneralAppendix, minute: 5),
                File("a.xlsx", StagingFileCategory.GeneralAppendix, minute: 5));

            Assert.Equal(FileType.ProposalPdf, types["antrag-1.pdf"]);
            Assert.Equal(FileType.ProjectDescription, types["antrag-2.pdf"]);
            // same time: the file name decides
            Assert.Equal(FileType.DataRequestDescription, types["a.xlsx"]);
            Assert.Equal(FileType.ProjectDescription, types["b.xlsx"]);
        }

        [Fact]
        public void WithoutFeasibilityCategory_TheFirstJsonFileIsTheFeasibilityQuery()
        {
            var types = Classify(
                File("antrag.pdf", StagingFileCategory.ProposalPdf),
                File("first.json", StagingFileCategory.GeneralAppendix, minute: 1),
                File("second.json", StagingFileCategory.Unknown, minute: 2),
                File("query", StagingFileCategory.GeneralAppendix, minute: 0, contentType: "application/json; charset=utf-8"));

            Assert.Equal(FileType.FeasibilityQuery, types["query"]);
            Assert.Equal(FileType.ProjectDescription, types["first.json"]);
            Assert.Equal(FileType.ProjectDescription, types["second.json"]);
        }

        [Fact]
        public void FeasibilityCategory_WinsOverAnEarlierJsonFile()
        {
            var types = Classify(
                File("early.json", StagingFileCategory.GeneralAppendix, minute: 0),
                File("query.txt", StagingFileCategory.FeasibilityQuery, minute: 9));

            Assert.Equal(FileType.FeasibilityQuery, types["query.txt"]);
            Assert.Equal(FileType.ProjectDescription, types["early.json"]);
        }

        [Fact]
        public void ExcelOutsideTheGeneralAppendix_IsNoDataSetDescription()
        {
            var types = Classify(
                File("liste.xlsx", StagingFileCategory.ContractCondition),
                File("tabelle", StagingFileCategory.GeneralAppendix, contentType: "application/vnd.ms-excel"));

            Assert.Equal(FileType.ProjectDescription, types["liste.xlsx"]);
            Assert.Equal(FileType.DataRequestDescription, types["tabelle"]);
        }

        [Fact]
        public void EthicsVote_StaysEthicsCommittee_EvenAsJson() =>
            Assert.Equal(FileType.EthicsCommittee, Classify(File("votum.json", StagingFileCategory.EthicsVote))["votum.json"]);

        [Fact]
        public void NoFiles_NoTypes() => Assert.Empty(Classify());
    }
}
