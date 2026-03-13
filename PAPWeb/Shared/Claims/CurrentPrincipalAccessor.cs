// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using PAP.Domain.Models.PAP.User;
using PAP.Web.Services.BackgroundServices;
using System.Security.Claims;

namespace PAP.Web.Shared.Claims
{
    public class CurrentPrincipalAccessor : ICurrentPrincipalAccessor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IBackgroundExecutionContextAccessor _backgroundExecutionContextAccessor;
        private readonly ILogger<CurrentPrincipalAccessor> _logger;

        public CurrentPrincipalAccessor(
            IHttpContextAccessor httpContextAccessor,
            IBackgroundExecutionContextAccessor backgroundExecutionContextAccessor,
            ILogger<CurrentPrincipalAccessor> logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _backgroundExecutionContextAccessor = backgroundExecutionContextAccessor;
            _logger = logger;
        }

        public ClaimsPrincipal Principal
        {
            get
            {
                return _backgroundExecutionContextAccessor.Principal
                       ?? _httpContextAccessor.HttpContext?.User
                       ?? new ClaimsPrincipal();
            }
        }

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

        public string? TenantId
        {
            get
            {
                var backgroundTenant = _backgroundExecutionContextAccessor.TenantId;
                if (backgroundTenant is not null)
                {
                    return backgroundTenant;
                }

                return Principal.FindFirstValue(PAPClaimTypes.TenantKey);
            }
        }
    }
}
