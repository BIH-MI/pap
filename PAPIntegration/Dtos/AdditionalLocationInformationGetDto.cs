using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// AdditionalLocationInformationGetDto
    /// </summary>
    public class AdditionalLocationInformationGetDto
    {
        /// <summary>
        /// Gets or Sets Location
        /// </summary>
        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets LegalBasis
        /// </summary>
        [JsonPropertyName("legalBasis")]
        public bool LegalBasis { get; set; }

        /// <summary>
        /// Gets or Sets LocationPublicationName
        /// </summary>
        [JsonPropertyName("locationPublicationName")]
        public string LocationPublicationName { get; set; } = string.Empty;
    }
}