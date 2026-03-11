namespace PAPIntegration.Contracts
{
    public sealed class ProposalImportPayload
    {
        public Guid TenantId { get; set; }

        public required string SourceSystem { get; set; }
        public required string ExternalRequestId { get; set; }
        public required string RawProposalId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime ImportedAtUtc { get; set; }
        public ProjectImportPayload Project { get; set; } = new();
        public DataRequestImportPayload DataRequest { get; set; } = new();
        public List<ImportedFilePayload> Files { get; set; } = new();
    }
}
