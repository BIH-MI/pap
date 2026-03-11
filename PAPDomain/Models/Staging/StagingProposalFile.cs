namespace PAP.Domain.Models.Staging
{
    public class StagingProposalFile
    {
        public Guid Id { get; set; }
        public Guid ProposalId { get; set; }
        public virtual StagingProposal Proposal { get; set; } = default!;

        public string ExternalFileId { get; set; } = default!;
        public string FileName { get; set; } = default!;
        public StagingFileCategory FileCategory { get; set; }
        public string ContentType { get; set; } = default!;

        public long FileSize { get; set; }

        public required byte[] Content { get; set; }
        public string ChecksumAlgorithm { get; set; } = "SHA256";
        public string ChecksumHex { get; set; } = default!;

        public DateTimeOffset CreatedAtUtc { get; set; }
    }
}
