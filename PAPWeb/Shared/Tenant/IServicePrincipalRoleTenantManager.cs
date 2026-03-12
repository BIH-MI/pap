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

using PAP.Domain.Models.Identity;
using System.Security.Claims;

namespace PAP.Web.Shared.Tenant
{
    public interface IServicePrincipalRoleTenantManager
    {
        Task<IList<Claim>> GetClaimsAsync(
        ServicePrincipal servicePrincipal,
        string? tenantId,
        CancellationToken cancellationToken = default);
    }
}
