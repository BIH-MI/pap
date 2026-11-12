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
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Services.ExternalDataService;

namespace PAP.Web.Test.Services
{
    /// <summary>REDCap gets the typed files of the FDPG import, other projects their first description files; the fields are filled without gaps.</summary>
    public class RedCapDocumentUploadTests
    {
        private static Project ProjectWith(params (int Id, FileType Type)[] files)
        {
            var project = new Project { Name = "p", PublicID = "p-1", Tenant = "t" };
            foreach (var (id, type) in files)
                project.Files.Add(new PAPFile { ID = id, FileName = $"{type}-{id}", ContentType = "x", Content = [], FileType = type });
            return project;
        }

        private static List<(string Field, string File)> Uploads(Project project) =>
            ProjectExternalTransferService.DocumentUploads(project).Select(x => (x.Field, x.File.FileName)).ToList();

        [Fact]
        public void ImportedProject_SendsOnlyTheTypedFiles_InTheirOrder()
        {
            var project = ProjectWith(
                (1, FileType.ProjectDescription),
                (2, FileType.DataRequestDescription),
                (3, FileType.FeasibilityQuery),
                (4, FileType.ProposalPdf),
                (5, FileType.EthicsCommittee));

            Assert.Equal(
                [("doc_upload", "ProposalPdf-4"), ("doc_upload2", "FeasibilityQuery-3"), ("doc_upload3", "DataRequestDescription-2")],
                Uploads(project));
        }

        [Fact]
        public void ImportedProject_FillsTheFieldsWithoutGaps() =>
            Assert.Equal(
                [("doc_upload", "ProposalPdf-2"), ("doc_upload2", "DataRequestDescription-3")],
                Uploads(ProjectWith((1, FileType.ProjectDescription), (2, FileType.ProposalPdf), (3, FileType.DataRequestDescription))));

        [Fact]
        public void ImportedProject_WithoutProposalPdf_StartsWithTheFirstField() =>
            Assert.Equal(
                [("doc_upload", "FeasibilityQuery-2")],
                Uploads(ProjectWith((1, FileType.ProjectDescription), (2, FileType.FeasibilityQuery))));

        [Fact]
        public void OtherProject_SendsTheFirstThreeDescriptionFiles() =>
            Assert.Equal(
                [("doc_upload", "ProjectDescription-1"), ("doc_upload2", "ProjectDescription-2"), ("doc_upload3", "ProjectDescription-3")],
                Uploads(ProjectWith(
                    (3, FileType.ProjectDescription), (1, FileType.ProjectDescription), (4, FileType.ProjectDescription),
                    (2, FileType.ProjectDescription), (5, FileType.ProjectAttachment))));
    }
}
