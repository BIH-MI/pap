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

using PAPIntegration.Dtos;
using PAPWorker.Services;

namespace PAPWorker.Test
{
    /// <summary>An institute that is an MII location has no name in the FDPG API, only the key of the location.</summary>
    public class InstituteNameTests
    {
        private static readonly Dictionary<string, string> Labels = new() { ["UKF"] = "Universitätsklinikum Frankfurt" };

        [Fact]
        public void NameWins() =>
            Assert.Equal("Institut X", ProposalImportService.InstituteName(new InstituteDto { Name = "Institut X", MiiLocation = "UKF" }, Labels));

        [Fact]
        public void MiiLocation_GetsItsDisplayName() =>
            Assert.Equal("Universitätsklinikum Frankfurt", ProposalImportService.InstituteName(new InstituteDto { MiiLocation = "UKF" }, Labels));

        [Fact]
        public void UnknownMiiLocation_KeepsTheKey() =>
            Assert.Equal("XYZ", ProposalImportService.InstituteName(new InstituteDto { MiiLocation = "XYZ" }, Labels));

        [Fact]
        public void NeitherNameNorLocation_StaysEmpty()
        {
            Assert.Null(ProposalImportService.InstituteName(new InstituteDto(), Labels));
            Assert.Null(ProposalImportService.InstituteName(null, Labels));
        }
    }
}
