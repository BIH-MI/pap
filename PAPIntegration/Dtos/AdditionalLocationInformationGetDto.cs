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
    /// AdditionalLocationInformationGetDto
    /// </summary>
    public class AdditionalLocationInformationGetDto
    {
        /// <summary>
        /// Gets or Sets Location
        /// </summary>
        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets LegalBasis
        /// </summary>
        [JsonPropertyName("legalBasis")]
        public bool LegalBasis { get; set; }

        /// <summary>
        /// Gets or Sets LocationPublicationName
        /// </summary>
        [JsonPropertyName("locationPublicationName")]
        public string LocationPublicationName { get; set; } = string.Empty;
    }
}