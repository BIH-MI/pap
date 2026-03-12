using PAP.Domain.Models.PAP.User;
using System.Security.Claims;

namespace PAP.Web.Shared.Claims
{
    public class CurrentPrincipalAccessor : ICurrentPrincipalAccessor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentPrincipalAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public ClaimsPrincipal Principal =>
            _httpContextAccessor.HttpContext?.User ?? new ClaimsPrincipal();

        public bool IsAuthenticated =>
            Principal.Identity?.IsAuthenticated ?? false;

        public string? PrincipalId =>
            Principal.FindFirstValue(PAPClaimTypes.PrincipalId)
            ?? Principal.FindFirstValue(ClaimTypes.NameIdentifier);

        public PrincipalType? PrincipalType
        {
            get
            {
                var raw = Principal.FindFirstValue(PAPClaimTypes.PrincipalType);

                if (string.IsNullOrWhiteSpace(raw))
                {
                    return null;
                }

                return Enum.TryParse<PrincipalType>(raw, ignoreCase: true, out var value)
                    ? value
                    : null;
            }
        }

        public string? TenantId =>
            Principal.FindFirstValue(PAPClaimTypes.TenantKey);
    }
}
