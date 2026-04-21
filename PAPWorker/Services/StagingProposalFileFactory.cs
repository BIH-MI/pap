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

using PAP.Domain.Models.Staging;
using PAPIntegration.Checksums;

namespace PAPWorker.Services
{
    public sealed class StagingProposalFileFactory : IStagingProposalFileFactory
    {
        private readonly IChecksumService _checksumService;

        public StagingProposalFileFactory(IChecksumService checksumService)
        {
            _checksumService = checksumService;
        }

        public StagingProposalFile Create(
            string externalFileId,
            string fileName,
            string contentType,
            byte[] content,
            StagingFileCategory fileCategory)
        {
            ArgumentNullException.ThrowIfNull(content);

            return new StagingProposalFile
            {
                Id = Guid.NewGuid(),
                ExternalFileId = externalFileId,
                FileName = fileName,
                ContentType = string.IsNullOrWhiteSpace(contentType)
                    ? "application/octet-stream"
                    : contentType,
                FileSize = content.LongLength,
                Content = content,
                ChecksumAlgorithm = _checksumService.Algorithm,
                ChecksumHex = _checksumService.ComputeHex(content),
                FileCategory = fileCategory,
                CreatedAtUtc = DateTimeOffset.UtcNow
            };
        }
    }
}
