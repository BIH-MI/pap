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

using System.ComponentModel.DataAnnotations.Schema;

namespace PAP.Domain.Models.Staging
{
    public class StagingProposal
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public required string SourceSystem { get; set; }
        public required string ExternalRequestId { get; set; }
        public int? PapProjectId { get; set; }

        public required string PayloadType { get; set; }
        public int SchemaVersion { get; set; }

        public required string PayloadJson { get; set; }

        public IntegrationInboxStatus Status { get; set; } = IntegrationInboxStatus.New;
        public int Attempts { get; set; }

        public string? LastError { get; set; }

        public DateTimeOffset ReceivedAtUtc { get; set; }
        public DateTimeOffset? ProcessingStartedAtUtc { get; set; }
        public DateTimeOffset? ProcessedAtUtc { get; set; }

        public string? CorrelationId { get; set; }

        public virtual ICollection<StagingProposalFile> Files { get; set; } = [];
    }
}
