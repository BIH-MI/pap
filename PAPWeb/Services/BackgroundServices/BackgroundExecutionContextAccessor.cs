using System.Security.Claims;

namespace PAP.Web.Services.BackgroundServices
{
    public class BackgroundExecutionContextAccessor : IBackgroundExecutionContextAccessor
    {
        private static readonly AsyncLocal<ClaimsPrincipal?> PrincipalSlot = new();
        private static readonly AsyncLocal<string?> TenantSlot = new();

        public ClaimsPrincipal? Principal
        {
            get => PrincipalSlot.Value;
            set => PrincipalSlot.Value = value;
        }

        public string? TenantId
        {
            get => TenantSlot.Value;
            set => TenantSlot.Value = value;
        }
    }
}
