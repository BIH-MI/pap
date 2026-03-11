using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// PlannedPublicationDto
    /// </summary>
    public class PlannedPublicationDto
    {
        /// <summary>
        /// Gets or Sets Publications
        /// </summary>
        [JsonPropertyName("publications")]
        public List<PublicationDto> Publications { get; set; } = new();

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
        /// Gets or Sets NoPublicationPlanned
        /// </summary>
        [JsonPropertyName("noPublicationPlanned")]
        public bool NoPublicationPlanned { get; set; }
    }
}