using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// SelectionOfCasesDto
    /// </summary>
    public class SelectionOfCasesDto
    {
        /// <summary>
        /// Gets or Sets DifeSelectionOfCases
        /// </summary>
        [JsonPropertyName("difeSelectionOfCases")]
        public DifeSelectionOfCasesDto DifeSelectionOfCases { get; set; } = new();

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