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
    /// ProjectResponsibleDto
    /// </summary>
    public class ProjectResponsibleDto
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
        /// Gets or Sets ProjectResponsibility
        /// </summary>
        [JsonPropertyName("projectResponsibility")]
        public ProjectResponsibilityDto ProjectResponsibility { get; set; } = new();

        /// <summary>
        /// Gets or Sets AddedByFdpg
        /// </summary>
        [JsonPropertyName("addedByFdpg")]
        public bool AddedByFdpg { get; set; }
    }
}