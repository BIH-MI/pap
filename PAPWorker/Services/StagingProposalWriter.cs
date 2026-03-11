using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Domain.Models.Staging;
using PAPIntegration.Contracts;
using PAPIntegration.Serialization;

namespace PAPWorker.Services
{
    public sealed class StagingProposalWriter : IStagingProposalWriter
    {
        private readonly StagingContext _stagingContext;

        public StagingProposalWriter(StagingContext stagingContext)
        {
            _stagingContext = stagingContext;
        }

        public Task<bool> ExistsAsync(
            Guid tenantId,
            string sourceSystem,
            string externalRequestId,
            CancellationToken cancellationToken)
        {
            return _stagingContext.Set<StagingProposal>().AnyAsync(
                x => x.TenantId == tenantId
                     && x.SourceSystem == sourceSystem
                     && x.ExternalRequestId == externalRequestId,
                cancellationToken);
        }

        public async Task WriteAsync(
            Guid tenantId,
            string sourceSystem,
            string externalRequestId,
            string correlationId,
            ProposalImportPayload payload,
            IReadOnlyCollection<StagingProposalFile> files,
            CancellationToken cancellationToken)
        {
            var proposal = new StagingProposal
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                SourceSystem = sourceSystem,
                ExternalRequestId = externalRequestId,
                PayloadType = nameof(ProposalImportPayload),
                SchemaVersion = 1,
                PayloadJson = IntegrationJsonSerializer.Serialize(payload),
                CorrelationId = correlationId,
                Status = 0,
                Attempts = 0,
                ReceivedAtUtc = DateTime.UtcNow,
                Files = [.. files]
            };

            _stagingContext.Set<StagingProposal>().Add(proposal);
            await _stagingContext.SaveChangesAsync(cancellationToken);
        }
    }
}
