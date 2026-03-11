using PAP.Domain.Models.Staging;
using PAPIntegration.Contracts;

namespace PAPWorker.Services
{
    public interface IStagingProposalWriter
    {
        Task<bool> ExistsAsync(
        Guid tenantId,
        string sourceSystem,
        string externalRequestId,
        CancellationToken cancellationToken);

        Task WriteAsync(
            Guid tenantId,
            string sourceSystem,
            string externalRequestId,
            string correlationId,
            ProposalImportPayload payload,
            IReadOnlyCollection<StagingProposalFile> files,
            CancellationToken cancellationToken);
    }
}
