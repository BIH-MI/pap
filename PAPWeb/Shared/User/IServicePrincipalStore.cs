using PAP.Domain.Models.Identity;

namespace PAP.Web.Shared.User
{
    public interface IServicePrincipalStore
    {
        Task<ServicePrincipal?> FindByIdAsync(string id, CancellationToken cancellationToken = default);

        Task<ServicePrincipal?> FindByClientIdAsync(string clientId, CancellationToken cancellationToken = default);
    }
}
