using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;

namespace PAP.Web.Shared.User
{
    public class ServicePrincipalStore : IServicePrincipalStore
    {
        private readonly IdentityContext _identityContext;

        public ServicePrincipalStore(IdentityContext identityContext)
        {
            _identityContext = identityContext;
        }

        public Task<ServicePrincipal?> FindByIdAsync(
            string id,
            CancellationToken cancellationToken = default)
        {
            return _identityContext.ServicePrincipals
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.IsActive, cancellationToken);
        }

        public Task<ServicePrincipal?> FindByClientIdAsync(
            string clientId,
            CancellationToken cancellationToken = default)
        {
            return _identityContext.ServicePrincipals
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ClientId == clientId && x.IsActive, cancellationToken);
        }
    }
}
