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

using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// ConditionalApprovalGetDto
    /// </summary>
    public class ConditionalApprovalGetDto
    {
        /// <summary>
        /// Gets or Sets Location
        /// </summary>
        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets IsAccepted
        /// </summary>
        [JsonPropertyName("isAccepted")]
        public bool IsAccepted { get; set; }

        /// <summary>
        /// Gets or Sets IsDizAccepted
        /// </summary>
        [JsonPropertyName("isDizAccepted")]
        public bool IsDizAccepted { get; set; }

        /// <summary>
        /// Gets or Sets DataAmount
        /// </summary>
        [JsonPropertyName("dataAmount")]
        public decimal DataAmount { get; set; }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [JsonPropertyName("_id")]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets CreatedAt
        /// </summary>
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// Gets or Sets IsContractSigned
        /// </summary>
        [JsonPropertyName("isContractSigned")]
        public bool? IsContractSigned { get; set; }

        /// <summary>
        /// Gets or Sets UploadId
        /// </summary>
        [JsonPropertyName("uploadId")]
        public string? UploadId { get; set; }

        /// <summary>
        /// Gets or Sets ConditionReasoning
        /// </summary>
        [JsonPropertyName("conditionReasoning")]
        public string? ConditionReasoning { get; set; }

        /// <summary>
        /// Gets or Sets ReviewedAt
        /// </summary>
        [JsonPropertyName("reviewedAt")]
        public DateTimeOffset? ReviewedAt { get; set; }

        /// <summary>
        /// Gets or Sets SignedAt
        /// </summary>
        [JsonPropertyName("signedAt")]
        public DateTimeOffset? SignedAt { get; set; }

        /// <summary>
        /// Gets or Sets IsLate
        /// </summary>
        [JsonPropertyName("isLate")]
        public bool? IsLate { get; set; }
    }
}