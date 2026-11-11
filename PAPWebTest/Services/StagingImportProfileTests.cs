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

using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Models.Profiles;
using PAPIntegration.Contracts;

namespace PAP.Web.Test.Services
{
    /// <summary>
    /// Interface texts (FDPG) may contain HTML: descriptions are stored sanitized, "other financing" without tags,
    /// plain text stays as it is.
    /// </summary>
    public class StagingImportProfileTests
    {
        private readonly IMapper _mapper = new MapperConfiguration(
            cfg => cfg.AddProfile<StagingImportProfile>(), NullLoggerFactory.Instance).CreateMapper();

        private Project MapProject(string? description, string? financiationOther = null) =>
            _mapper.Map<Project>(new ProjectImportPayload
            {
                Name = "Imported",
                Description = description,
                FinanciationOther = financiationOther,
                Financiation = [],
                ProjectKind = []
            });

        [Fact]
        public void HtmlDescription_IsStoredSanitized()
        {
            var project = MapProject(
                "<p onclick=\"alert(1)\">Ziel</p><ul><li>Kohorte</li></ul><script>alert(1)</script><img src=x onerror=alert(1)>"
                + "\n\nSiehe Anlage Projektantrag");

            Assert.Equal("<p>Ziel</p><ul><li>Kohorte</li></ul>\n\nSiehe Anlage Projektantrag", project.Description);
        }

        [Fact]
        public void HtmlDataDescription_IsStoredSanitized()
        {
            var request = _mapper.Map<DataRequest>(new DataRequestImportPayload
            {
                DataDescription = "<p>Labor</p><iframe src=\"https://evil.example\"></iframe>\n<p>Patienten</p>\nAnzahl:10"
            });

            Assert.Equal("<p>Labor</p>\n<p>Patienten</p>\nAnzahl:10", request.DataDescription);
        }

        [Theory]
        [InlineData("Plain description\n\nSiehe Anlage Projektantrag")]
        [InlineData("Anzahl < 5 & mehr > 3")]
        public void PlainText_StaysUnchanged(string text)
        {
            Assert.Equal(text, MapProject(text).Description);
            Assert.Equal(text, _mapper.Map<DataRequest>(new DataRequestImportPayload { DataDescription = text }).DataDescription);
        }

        [Theory]
        [InlineData("<p>DFG <b>Sachbeihilfe</b></p>", "DFG Sachbeihilfe")]
        [InlineData("<p>BMBF</p><script>alert(1)</script>", "BMBF")]
        [InlineData("Eigenmittel & Drittmittel", "Eigenmittel & Drittmittel")]
        [InlineData(null, null)]
        public void OtherFinanciation_LosesItsTags(string? financiationOther, string? expected) =>
            Assert.Equal(expected, MapProject("Description", financiationOther).FinanciationOther);
    }
}
