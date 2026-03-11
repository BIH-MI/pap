using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// ProjectResponsibilityDto
    /// </summary>
    public class ProjectResponsibilityDto
    {
        /// <summary>
        /// Gets or Sets ApplicantIsProjectResponsible
        /// </summary>
        [JsonPropertyName("applicantIsProjectResponsible")]
        public bool ApplicantIsProjectResponsible { get; set; }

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