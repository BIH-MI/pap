using PAPIntegration.Contracts;
using PAPIntegration.Dtos;

namespace PAPIntegration.Mapping
{
    public interface IProposalImportPayloadMapper
    {
        ProposalImportPayload Map(
            ProposalDetailsDto proposalDetailsDto,
            Guid tenantId,
            IReadOnlyCollection<ImportedFilePayload> files);
    }
}
