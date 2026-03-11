namespace PAP.Domain.Models.Staging
{
    public class StagingProposal
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public required string SourceSystem { get; set; }
        public required string ExternalRequestId { get; set; }

        public required string PayloadType { get; set; }
        public int SchemaVersion { get; set; }

        public required string PayloadJson { get; set; }

        public IntegrationInboxStatus Status { get; set; } = IntegrationInboxStatus.New;
        public int Attempts { get; set; }

        public string? LastError { get; set; }

        public DateTimeOffset ReceivedAtUtc { get; set; }
        public DateTimeOffset? ProcessingStartedAtUtc { get; set; }
        public DateTimeOffset? ProcessedAtUtc { get; set; }

        public string? CorrelationId { get; set; }

        public virtual ICollection<StagingProposalFile> Files { get; set; } = [];
    }
}
