using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// ConditionalApprovalGetDto
    /// </summary>
    public class ConditionalApprovalGetDto
    {
        /// <summary>
        /// Gets or Sets Location
        /// </summary>
        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets IsAccepted
        /// </summary>
        [JsonPropertyName("isAccepted")]
        public bool IsAccepted { get; set; }

        /// <summary>
        /// Gets or Sets IsDizAccepted
        /// </summary>
        [JsonPropertyName("isDizAccepted")]
        public bool IsDizAccepted { get; set; }

        /// <summary>
        /// Gets or Sets DataAmount
        /// </summary>
        [JsonPropertyName("dataAmount")]
        public decimal DataAmount { get; set; }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [JsonPropertyName("_id")]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets CreatedAt
        /// </summary>
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// Gets or Sets IsContractSigned
        /// </summary>
        [JsonPropertyName("isContractSigned")]
        public bool? IsContractSigned { get; set; }

        /// <summary>
        /// Gets or Sets UploadId
        /// </summary>
        [JsonPropertyName("uploadId")]
        public string? UploadId { get; set; }

        /// <summary>
        /// Gets or Sets ConditionReasoning
        /// </summary>
        [JsonPropertyName("conditionReasoning")]
        public string? ConditionReasoning { get; set; }

        /// <summary>
        /// Gets or Sets ReviewedAt
        /// </summary>
        [JsonPropertyName("reviewedAt")]
        public DateTimeOffset? ReviewedAt { get; set; }

        /// <summary>
        /// Gets or Sets SignedAt
        /// </summary>
        [JsonPropertyName("signedAt")]
        public DateTimeOffset? SignedAt { get; set; }

        /// <summary>
        /// Gets or Sets IsLate
        /// </summary>
        [JsonPropertyName("isLate")]
        public bool? IsLate { get; set; }
    }
}