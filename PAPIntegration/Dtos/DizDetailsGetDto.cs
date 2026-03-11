using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{

    /// <summary>
    /// DizDetailsGetDto
    /// </summary>
    public class DizDetailsGetDto
    {
        /// <summary>
        /// Gets or Sets Location
        /// </summary>
        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets DocumentationLinks
        /// </summary>
        [JsonPropertyName("documentationLinks")]
        public string DocumentationLinks { get; set; } = string.Empty;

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
        /// Gets or Sets LocalProjectIdentifier
        /// </summary>
        [JsonPropertyName("localProjectIdentifier")]
        public string? LocalProjectIdentifier { get; set; }
    }
}