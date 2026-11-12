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

namespace PAP.Domain.Models.PAP.Files
{
    public enum FileType : byte
    {
        ProjectDescription = 0,
        ProjectAttachment = 1,
        EthicsCommittee = 2,
        MaterialList = 4,

        // files of the FDPG import, see ImportedFileClassifier; they cannot be deleted in PAP
        ProposalPdf = 5,
        FeasibilityQuery = 6,
        DataRequestDescription = 7
    }
}
