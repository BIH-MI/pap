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