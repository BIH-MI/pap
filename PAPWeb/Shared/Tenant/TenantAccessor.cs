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


using PAP.Web.Services.BackgroundServices;
using System.Security.Claims;

namespace PAP.Web.Shared.Tenant
{
    public class TenantAccessor(IHttpContextAccessor httpContextAccessor, IBackgroundExecutionContextAccessor backgroundExecutionContextAccessor) : Domain.Tenant.ITenantAccessor<string>
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IBackgroundExecutionContextAccessor _backgroundExecutionContextAccessor = backgroundExecutionContextAccessor;

        public List<string>? Tenants
        {
            get
            {
                if (_backgroundExecutionContextAccessor.TenantId is not null)
                {
                    return [_backgroundExecutionContextAccessor.TenantId];
                }

                return _httpContextAccessor.HttpContext?.GetTenants();
            }
        }

        public string PrincipleId => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    }
}