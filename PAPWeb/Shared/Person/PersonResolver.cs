using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Web.Shared.Claims;

namespace PAP.Web.Shared.Person
{
    public class PersonResolver : IPersonResolver
    {
        private readonly PAPContext _papContext;
        private readonly ICurrentPrincipalAccessor _currentPrincipalAccessor;

        public PersonResolver(
            PAPContext papContext,
            ICurrentPrincipalAccessor currentPrincipalAccessor)
        {
            _papContext = papContext;
            _currentPrincipalAccessor = currentPrincipalAccessor;
        }

        public async Task<Domain.Models.PAP.User.Person?> GetCurrentPersonAsync(CancellationToken cancellationToken = default)
        {
            var principalId = _currentPrincipalAccessor.PrincipalId;
            var principalType = _currentPrincipalAccessor.PrincipalType;

            if (string.IsNullOrWhiteSpace(principalId) || principalType is null)
            {
                return null;
            }

            return await _papContext.Persons.FirstOrDefaultAsync(
                p => p.PrincipalId == principalId
                     && p.PrincipalType == principalType.Value,
                cancellationToken);
        }
    }
}
