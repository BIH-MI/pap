using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// ResearcherDto
    /// </summary>
    public class ResearcherDto
    {
        /// <summary>
        /// Gets or Sets Title
        /// </summary>
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets FirstName
        /// </summary>
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets LastName
        /// </summary>
        [JsonPropertyName("lastName")]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Affiliation
        /// </summary>
        [JsonPropertyName("affiliation")]
        public string Affiliation { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Email
        /// </summary>
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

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