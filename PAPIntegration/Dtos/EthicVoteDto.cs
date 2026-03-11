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