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
    /// ChecklistItem
    /// </summary>
    public class ChecklistItem
    {
        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [JsonPropertyName("_id")]
        public Object Id { get; set; }

        /// <summary>
        /// Gets or Sets QuestionKey
        /// </summary>
        [JsonPropertyName("questionKey")]
        public string QuestionKey { get; set; }

        /// <summary>
        /// Gets or Sets IsMultiple
        /// </summary>
        [JsonPropertyName("isMultiple")]
        public bool IsMultiple { get; set; }

        /// <summary>
        /// Gets or Sets Options
        /// </summary>
        [JsonPropertyName("options")]
        public List<ChecklistOption> Options { get; set; }

        /// <summary>
        /// Gets or Sets Answer
        /// </summary>
        [JsonPropertyName("answer")]
        public List<string> Answer { get; set; }

        /// <summary>
        /// Gets or Sets IsAnswered
        /// </summary>
        [JsonPropertyName("isAnswered")]
        public bool IsAnswered { get; set; }

        /// <summary>
        /// Gets or Sets Comment
        /// </summary>
        [JsonPropertyName("comment")]
        public string? Comment { get; set; }

        /// <summary>
        /// Gets or Sets Sublist
        /// </summary>
        [JsonPropertyName("sublist")]
        public List<ChecklistItem>? Sublist { get; set; }
    }
}