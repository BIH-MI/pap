using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// ProjectResponsibleDto
    /// </summary>
    public class ProjectResponsibleDto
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
        public ParticipantCategoryDto ParticipantCategory { get; set; } = new();

        /// <summary>
        /// Gets or Sets ParticipantRole
        /// </summary>
        [JsonPropertyName("participantRole")]
        public ParticipantRoleDto ParticipantRole { get; set; } = new();

        /// <summary>
        /// Gets or Sets ProjectResponsibility
        /// </summary>
        [JsonPropertyName("projectResponsibility")]
        public ProjectResponsibilityDto ProjectResponsibility { get; set; } = new();

        /// <summary>
        /// Gets or Sets AddedByFdpg
        /// </summary>
        [JsonPropertyName("addedByFdpg")]
        public bool AddedByFdpg { get; set; }
    }
}