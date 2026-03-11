using PAP.Domain.Models.Staging;
using PAPIntegration.Checksums;

namespace PAPWorker.Services
{
    public sealed class StagingProposalFileFactory : IStagingProposalFileFactory
    {
        private readonly IChecksumService _checksumService;

        public StagingProposalFileFactory(IChecksumService checksumService)
        {
            _checksumService = checksumService;
        }

        public StagingProposalFile Create(
            string externalFileId,
            string fileName,
            string contentType,
            byte[] content,
            StagingFileCategory fileCategory)
        {
            ArgumentNullException.ThrowIfNull(content);

            return new StagingProposalFile
            {
                Id = Guid.NewGuid(),
                ExternalFileId = externalFileId,
                FileName = fileName,
                ContentType = string.IsNullOrWhiteSpace(contentType)
                    ? "application/octet-stream"
                    : contentType,
                FileSize = content.LongLength,
                Content = content,
                ChecksumAlgorithm = _checksumService.Algorithm,
                ChecksumHex = _checksumService.ComputeHex(content),
                FileCategory = fileCategory,
                CreatedAtUtc = DateTime.UtcNow
            };
        }
    }
}
