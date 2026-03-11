using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// CohortDto
    /// </summary>
    public class CohortDto
    {
        /// <summary>
        /// Gets or Sets SelectedCohorts
        /// </summary>
        [JsonPropertyName("selectedCohorts")]
        public List<SelectedCohortDto> SelectedCohorts { get; set; } = new();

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

        /// <summary>
        /// Gets or Sets Details
        /// </summary>
        [JsonPropertyName("details")]
        public string? Details { get; set; }
    }
}