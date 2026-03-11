using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// RequestedDataDto
    /// </summary>
    public class RequestedDataDto
    {
        /// <summary>
        /// Gets or Sets PatientInfo
        /// </summary>
        [JsonPropertyName("patientInfo")]
        public string PatientInfo { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets DataInfo
        /// </summary>
        [JsonPropertyName("dataInfo")]
        public string DataInfo { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets DesiredDataAmount
        /// </summary>
        [JsonPropertyName("desiredDataAmount")]
        public decimal DesiredDataAmount { get; set; }

        /// <summary>
        /// Gets or Sets DesiredControlDataAmount
        /// </summary>
        [JsonPropertyName("desiredControlDataAmount")]
        public decimal DesiredControlDataAmount { get; set; }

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