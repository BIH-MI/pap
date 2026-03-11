using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// VariableSelectionDataDto
    /// </summary>
    public class VariableSelectionDataDto
    {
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
        /// Gets or Sets DIFE
        /// </summary>
        [JsonPropertyName("DIFE")]
        public DifeVariableSelectionDataDto? DIFE { get; set; } = new();
    }
}