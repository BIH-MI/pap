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
    /// ResourceAndRecontact
    /// </summary>
    public class ResourceAndRecontact
    {
        /// <summary>
        /// Gets or Sets HasEnoughResources
        /// </summary>
        [JsonPropertyName("hasEnoughResources")]
        public bool HasEnoughResources { get; set; }

        /// <summary>
        /// Gets or Sets IsRecontactingIntended
        /// </summary>
        [JsonPropertyName("isRecontactingIntended")]
        public bool IsRecontactingIntended { get; set; }

        /// <summary>
        /// Gets or Sets SuppSurveyReContacting
        /// </summary>
        [JsonPropertyName("suppSurveyReContacting")]
        public bool SuppSurveyReContacting { get; set; }

        /// <summary>
        /// Gets or Sets SuppSurveyReContactingText
        /// </summary>
        [JsonPropertyName("suppSurveyReContactingText")]
        public string SuppSurveyReContactingText { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets ReContactIncidental
        /// </summary>
        [JsonPropertyName("reContactIncidental")]
        public bool ReContactIncidental { get; set; }

        /// <summary>
        /// Gets or Sets ReContactIncidentalText
        /// </summary>
        [JsonPropertyName("reContactIncidentalText")]
        public string ReContactIncidentalText { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets UrgentIncidentalReContacting
        /// </summary>
        [JsonPropertyName("urgentIncidentalReContacting")]
        public bool UrgentIncidentalReContacting { get; set; }

        /// <summary>
        /// Gets or Sets UrgentIncidentalReContactingText
        /// </summary>
        [JsonPropertyName("urgentIncidentalReContactingText")]
        public string UrgentIncidentalReContactingText { get; set; } = string.Empty;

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