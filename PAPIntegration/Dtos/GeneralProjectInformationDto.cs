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
    /// GeneralProjectInformationDto
    /// </summary>
    public class GeneralProjectInformationDto
    {
        /// <summary>
        /// Gets or Sets ProjectTitle
        /// </summary>
        [JsonPropertyName("projectTitle")]
        public string ProjectTitle { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets DesiredStartTime
        /// </summary>
        [JsonPropertyName("desiredStartTime")]
        public DateTimeOffset? DesiredStartTime { get; set; }

        /// <summary>
        /// Gets or Sets ProjectDuration
        /// </summary>
        [JsonPropertyName("projectDuration")]
        public decimal ProjectDuration { get; set; }

        /// <summary>
        /// Gets or Sets ProjectFunding
        /// </summary>
        [JsonPropertyName("projectFunding")]
        public string ProjectFunding { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets FundingReferenceNumber
        /// </summary>
        [JsonPropertyName("fundingReferenceNumber")]
        public string FundingReferenceNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets DesiredStartTimeType
        /// </summary>
        [JsonPropertyName("desiredStartTimeType")]
        public string DesiredStartTimeType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Keywords
        /// </summary>
        [JsonPropertyName("keywords")]
        public List<string> Keywords { get; set; } = new();

        /// <summary>
        /// _id to be used for adding tasks. Changes will be ignored
        /// </summary>
        /// <value>_id to be used for adding tasks. Changes will be ignored</value>
        [JsonPropertyName("_id")]
        public string? Id { get; set; }

        /// <summary>
        /// Changes will be ignored
        /// </summary>
        /// <value>Changes will be ignored</value>
        [JsonPropertyName("isDone")]
        public bool? IsDone { get; set; }
    }
}