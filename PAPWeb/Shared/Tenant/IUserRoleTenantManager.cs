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

using Microsoft.AspNetCore.Identity;
using PAP.Domain.Models.Identity;
using System.Security.Claims;

namespace PAP.Web.Shared.Tenant
{
    public interface IUserRoleTenantManager
    {
        Task<IdentityResult> AssignRoleToUserInTenantAsync(string userId, string roleName, string tenantId, CancellationToken cancellationToken = default);
        Task<IdentityResult> AssignRoleToUserInTenantAsync(ApplicationUser user, string roleName, string tenantId, CancellationToken cancellationToken = default);

        Task<IdentityResult> AssignRoleByIdToUserInTenantAsync(string userId, string roleId, string tenantId, CancellationToken cancellationToken = default);
        Task<IdentityResult> RemoveRoleFromUserInTenantAsync(string userId, string roleName, string tenantId, CancellationToken cancellationToken = default);
        Task<IdentityResult> RemoveUserFromTenantAsync(string userId, string tenantId, CancellationToken cancellationToken = default);
        Task<List<ApplicationTenant>> GetTenantsForUserAsync(string userId, CancellationToken cancellationToken = default);
        Task<List<ApplicationRole>> GetRolesForUserInTenantAsync(string userId, string tenantId, CancellationToken cancellationToken = default);
        Task<List<ApplicationUser>> GetUsersInRoleForTenantAsync(string roleName, string tenantId, CancellationToken cancellationToken = default);
        Task<IList<Claim>> GetClaimsAsync(ApplicationUser user, string? tenantId = null, CancellationToken cancellationToken = default);
        Task<bool> IsUserInRoleInTenantAsync(string userId, string roleName, string tenantId, CancellationToken cancellationToken = default);
        Task<IList<string>> GetRolesAsync(ApplicationUser user, string? tenantId = null, CancellationToken cancellationToken = default);
    }
}