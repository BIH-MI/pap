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
    /// ParticipantDto
    /// </summary>
    public class ParticipantDto
    {
        /// <summary>
        /// Gets or Sets Researcher
        /// </summary>
        [JsonPropertyName("researcher")]
        public ResearcherDto Researcher { get; set; } = new();

        /// <summary>
        /// Gets or Sets Institute
        /// </summary>
        [JsonPropertyName("institute")]
        public InstituteDto Institute { get; set; } = new();

        /// <summary>
        /// Gets or Sets ParticipantCategory
        /// </summary>
        [JsonPropertyName("participantCategory")]
        public ParticipantCategoryDto ParticipantCategory { get; set; } = new();

        /// <summary>
        /// Gets or Sets ParticipantRole
        /// </summary>
        [JsonPropertyName("participantRole")]
        public ParticipantRoleDto ParticipantRole { get; set; } = new();

        /// <summary>
        /// Gets or Sets AddedByFdpg
        /// </summary>
        [JsonPropertyName("addedByFdpg")]
        public bool AddedByFdpg { get; set; }

        /// <summary>
        /// _id to be used for adding tasks. If you like to push a new item into the array: Use \&quot;NEW_ID\&quot; as the value for \&quot;_id\&quot;. Id keeps reference inside the array. Make sure to pass it on update and not to on creation of proposal
        /// </summary>
        /// <value>_id to be used for adding tasks. If you like to push a new item into the array: Use \&quot;NEW_ID\&quot; as the value for \&quot;_id\&quot;. Id keeps reference inside the array. Make sure to pass it on update and not to on creation of proposal</value>
        [JsonPropertyName("_id")]
        public string? Id { get; set; }
    }
}