namespace PAPIntegration.Contracts
{
    public sealed class ProjectImportPayload
    {
        public string? Name { get; set; }
        public string? Petname { get; set; }
        public string? Description { get; set; }

        public List<string> Financiation { get; set; }
        public string? FinanciationOther { get; set; }

        public List<string> ProjectKind { get; set; } 
        public string? ProjectKindOther { get; set; }

        public string? CentrumOther { get; set; }

        public string? Status { get; set; }
        public DateTimeOffset? DateCreatedUtc { get; set; }

        public bool EthicsCommitteeLater { get; set; }
    }
}
