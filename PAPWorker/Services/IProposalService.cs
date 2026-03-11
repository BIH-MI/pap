using PAPIntegration.Dtos;

namespace PAPWorker.Services
{
    public interface IProposalService
    {
        public Task<IEnumerable<ProposalDto>> GetAllAsync(PanelQuery panelQuery, ProposalDto.LocationStateEnum? locationState = null, CancellationToken cancellationToken = default);
        public Task<ProposalDetailsDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
        public Task<byte[]> DownloadProposalPdfAsync(string proposalId, CancellationToken cancellationToken = default);
        public Task<byte[]> DownloadUploadAsync(string proposalId, string uploadId, CancellationToken cancellationToken = default);
    }
}
