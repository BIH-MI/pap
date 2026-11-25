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
    public sealed class ProjectImportPayload
    {
        public string? Name { get; set; }
        public string? Petname { get; set; }
        public string? Description { get; set; }

        public List<string> Financiation { get; set; }
        public string? FinanciationOther { get; set; }

        public List<string> ProjectKind { get; set; } 
        public string? ProjectKindOther { get; set; }

        public string? CentrumOther { get; set; }

        public string? Status { get; set; }
        public DateTimeOffset? DateCreatedUtc { get; set; }

        public bool EthicsCommitteeLater { get; set; }
    }
}
