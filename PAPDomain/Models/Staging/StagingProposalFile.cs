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

namespace PAP.Domain.Models.Staging
{
    public class StagingProposalFile
    {
        public Guid Id { get; set; }
        public Guid ProposalId { get; set; }
        public virtual StagingProposal Proposal { get; set; } = default!;

        public string ExternalFileId { get; set; } = default!;
        public string FileName { get; set; } = default!;
        public StagingFileCategory FileCategory { get; set; }
        public string ContentType { get; set; } = default!;

        public long FileSize { get; set; }

        public required byte[] Content { get; set; }
        public string ChecksumAlgorithm { get; set; } = "SHA256";
        public string ChecksumHex { get; set; } = default!;

        public DateTimeOffset CreatedAtUtc { get; set; }
    }
}
