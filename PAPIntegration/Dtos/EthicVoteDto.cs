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
    /// EthicVoteDto
    /// </summary>
    public class EthicVoteDto
    {
        /// <summary>
        /// Gets or Sets IsExisting
        /// </summary>
        [JsonPropertyName("isExisting")]
        public bool IsExisting { get; set; }

        /// <summary>
        /// Gets or Sets EthicsCommittee
        /// </summary>
        [JsonPropertyName("ethicsCommittee")]
        public string EthicsCommittee { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets EthicsVoteNumber
        /// </summary>
        [JsonPropertyName("ethicsVoteNumber")]
        public string EthicsVoteNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets VoteFromDate
        /// </summary>
        [JsonPropertyName("voteFromDate")]
        public DateTimeOffset VoteFromDate { get; set; }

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