namespace PAPIntegration.Contracts
{
    public sealed class ImportedFilePayload
    {
        public required string ExternalFileId { get; set; }
        public required string FileName { get; set; }
        public string ContentType { get; set; } = "application/octet-stream";
        public long FileSize { get; set; }

        public string ChecksumAlgorithm { get; set; } = "SHA256";
        public required string ChecksumHex { get; set; }

        public required string FileRole { get; set; }
    }
}
