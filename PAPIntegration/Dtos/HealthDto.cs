using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// HealthDto
    /// </summary>
    public class HealthDto
    {
        /// <summary>
        /// Gets or Sets SoftwareVersion
        /// </summary>
        [JsonPropertyName("softwareVersion")]
        public Object SoftwareVersion { get; set; } = new();

        /// <summary>
        /// Gets or Sets ReleaseDate
        /// </summary>
        [JsonPropertyName("releaseDate")]
        public Object ReleaseDate { get; set; } = new();

        /// <summary>
        /// Gets or Sets ReleaseTime
        /// </summary>
        [JsonPropertyName("releaseTime")]
        public Object ReleaseTime { get; set; } = new();

        /// <summary>
        /// Gets or Sets ReleaseNoOfDate
        /// </summary>
        [JsonPropertyName("releaseNoOfDate")]
        public Object ReleaseNoOfDate { get; set; } = new();

        /// <summary>
        /// Gets or Sets Env
        /// </summary>
        [JsonPropertyName("env")]
        public Object Env { get; set; } = new();
    }
}
