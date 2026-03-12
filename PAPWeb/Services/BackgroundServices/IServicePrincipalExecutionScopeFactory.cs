namespace PAP.Web.Services.BackgroundServices
{
    public interface IServicePrincipalExecutionScopeFactory
    {
        Task<IDisposable> BeginAsync(
        string clientId,
        string tenantId,
        CancellationToken cancellationToken = default);
    }
}
