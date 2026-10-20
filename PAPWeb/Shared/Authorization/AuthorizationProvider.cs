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

using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using PAP.Web.Shared.Claims;

namespace PAP.Web.Shared.Authorization
{
    internal class AuthorizationProvider(IOptions<AuthorizationOptions> options) : IAuthorizationPolicyProvider
    {
        private DefaultAuthorizationPolicyProvider FallbackPolicyAsync { get; } = new DefaultAuthorizationPolicyProvider(options);

        /// <summary>
        ///
        /// </summary>
        /// <param name="policyName"></param>
        /// <returns></returns>
        public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            if (policyName.StartsWith(PAPClaimTypes.Permission, StringComparison.OrdinalIgnoreCase))
            {
                // explicit policies replace the fallback policy, so they must contain its requirements as well
                var policy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser();
                policy.AddRequirements(new UserApprovedRequirement(), new PermissionRequirement(policyName));

                return Task.FromResult<AuthorizationPolicy?>(policy.Build());
            }

            if (policyName.StartsWith(UserApprovedAttribute.POLICYPREFIX, StringComparison.OrdinalIgnoreCase))
            {
                var policy = new AuthorizationPolicyBuilder();
                policy.AddRequirements(new UserApprovedRequirement());

                return Task.FromResult<AuthorizationPolicy?>(policy.Build());
            }

            return FallbackPolicyAsync.GetPolicyAsync(policyName);
        }

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => FallbackPolicyAsync.GetDefaultPolicyAsync();

        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => FallbackPolicyAsync.GetFallbackPolicyAsync();
    }
}