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

namespace PAPIntegration.Contracts
{
    public sealed class ImportedFilePayload
    {
        public required string ExternalFileId { get; set; }
        public required string FileName { get; set; }
        public string ContentType { get; set; } = "application/octet-stream";
        public long FileSize { get; set; }

        public string ChecksumAlgorithm { get; set; } = "SHA256";
        public required string ChecksumHex { get; set; }

        public required string FileRole { get; set; }
    }
}
