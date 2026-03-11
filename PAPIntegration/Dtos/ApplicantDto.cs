using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// ApplicantDto
    /// </summary>
    public class ApplicantDto
    {
        /// <summary>
        /// Gets or Sets Researcher
        /// </summary>
        [JsonPropertyName("researcher")]
        public ResearcherDto Researcher { get; set; } = new();

        /// <summary>
        /// Gets or Sets Institute
        /// </summary>
        [JsonPropertyName("institute")]
        public InstituteDto Institute { get; set; } = new();

        /// <summary>
        /// Gets or Sets ParticipantCategory
        /// </summary>
        [JsonPropertyName("participantCategory")]
        public ParticipantCategoryOptionalDto ParticipantCategory { get; set; } = new();

        /// <summary>
        /// Gets or Sets ParticipantRole
        /// </summary>
        [JsonPropertyName("participantRole")]
        public ParticipantRoleDto ParticipantRole { get; set; } = new();
    }
}