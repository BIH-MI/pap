using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// InformationOnRequestedBioSamples
    /// </summary>
    public class InformationOnRequestedBioSamples
    {
        /// <summary>
        /// Gets or Sets NoSampleRequired
        /// </summary>
        [JsonPropertyName("noSampleRequired")]
        public bool NoSampleRequired { get; set; }

        /// <summary>
        /// Gets or Sets LaboratoryResources
        /// </summary>
        [JsonPropertyName("laboratoryResources")]
        public string LaboratoryResources { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Biosamples
        /// </summary>
        [JsonPropertyName("biosamples")]
        public List<BiosampleDto> Biosamples { get; set; } = new();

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