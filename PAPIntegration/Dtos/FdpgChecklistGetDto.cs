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
    /// FdpgChecklistGetDto
    /// </summary>
    public class FdpgChecklistGetDto
    {
        // <summary>
        /// Gets or Sets IsRegistrationLinkSent
        /// </summary>
        [JsonPropertyName("isRegistrationLinkSent")]
        public bool IsRegistrationLinkSent { get; set; }

        /// <summary>
        /// Gets or Sets CheckListVerification
        /// </summary>
        [JsonPropertyName("checkListVerification")]
        public List<ChecklistItem> CheckListVerification { get; set; }

        /// <summary>
        /// Gets or Sets ProjectProperties
        /// </summary>
        [JsonPropertyName("projectProperties")]
        public List<ChecklistItem> ProjectProperties { get; set; }

        /// <summary>
        /// Gets or Sets FdpgInternalCheckNotes
        /// </summary>
        [JsonPropertyName("fdpgInternalCheckNotes")]
        public string? FdpgInternalCheckNotes { get; set; }
    }
}