using PAP.Domain.Models.Staging;

namespace PAPWorker.Services
{
    public interface IStagingProposalFileFactory
    {
        StagingProposalFile Create(
        string externalFileId,
        string fileName,
        string contentType,
        byte[] content,
        StagingFileCategory fileCategory);
    }
}
