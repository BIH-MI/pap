using System.Threading.Tasks;

namespace PAPWorker.Services
{
    public interface IProposalImportService
    {
        Task ImportPendingProposalsAsync(CancellationToken cancellationToken);
    }
}
