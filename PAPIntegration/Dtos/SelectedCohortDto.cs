using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// SelectedCohortDto
    /// </summary>
    public class SelectedCohortDto
    {
        /// <summary>
        /// Gets or Sets Label
        /// </summary>
        [JsonPropertyName("label")]
        public string Label { get; set; } = string.Empty;

        /// <summary>
        /// _id to be used for adding tasks. If you like to push a new item into the array: Use \&quot;NEW_ID\&quot; as the value for \&quot;_id\&quot;. Id keeps reference inside the array. Make sure to pass it on update and not to on creation of proposal
        /// </summary>
        /// <value>_id to be used for adding tasks. If you like to push a new item into the array: Use \&quot;NEW_ID\&quot; as the value for \&quot;_id\&quot;. Id keeps reference inside the array. Make sure to pass it on update and not to on creation of proposal</value>
        [JsonPropertyName("_id")]
        public string? Id { get; set; }

        /// <summary>
        /// Gets or Sets FeasibilityQueryId
        /// </summary>
        [JsonPropertyName("feasibilityQueryId")]
        public decimal? FeasibilityQueryId { get; set; }

        /// <summary>
        /// Gets or Sets Comment
        /// </summary>
        [JsonPropertyName("comment")]
        public string? Comment { get; set; }

        /// <summary>
        /// Gets or Sets UploadId
        /// </summary>
        [JsonPropertyName("uploadId")]
        public string? UploadId { get; set; }

        /// <summary>
        /// Gets or Sets IsManualUpload
        /// </summary>
        [JsonPropertyName("isManualUpload")]
        public bool? IsManualUpload { get; set; }

        /// <summary>
        /// Gets or Sets NumberOfPatients
        /// </summary>
        [JsonPropertyName("numberOfPatients")]
        public decimal? NumberOfPatients { get; set; }
    }
}