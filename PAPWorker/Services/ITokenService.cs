namespace PAPWorker.Services
{
    public interface ITokenService
    {
        Task<string> GetTokenAsync(CancellationToken cancellationToken = default);
    }
}