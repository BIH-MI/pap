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
    /// HealthDto
    /// </summary>
    public class HealthDto
    {
        /// <summary>
        /// Gets or Sets SoftwareVersion
        /// </summary>
        [JsonPropertyName("softwareVersion")]
        public Object SoftwareVersion { get; set; } = new();

        /// <summary>
        /// Gets or Sets ReleaseDate
        /// </summary>
        [JsonPropertyName("releaseDate")]
        public Object ReleaseDate { get; set; } = new();

        /// <summary>
        /// Gets or Sets ReleaseTime
        /// </summary>
        [JsonPropertyName("releaseTime")]
        public Object ReleaseTime { get; set; } = new();

        /// <summary>
        /// Gets or Sets ReleaseNoOfDate
        /// </summary>
        [JsonPropertyName("releaseNoOfDate")]
        public Object ReleaseNoOfDate { get; set; } = new();

        /// <summary>
        /// Gets or Sets Env
        /// </summary>
        [JsonPropertyName("env")]
        public Object Env { get; set; } = new();
    }
}
