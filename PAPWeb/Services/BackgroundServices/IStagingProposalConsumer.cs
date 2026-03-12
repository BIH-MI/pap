namespace PAP.Web.Services.BackgroundServices
{
    public interface IStagingProposalConsumer
    {
        Task<int> ProcessBatchAsync(CancellationToken cancellationToken);
    }
}
