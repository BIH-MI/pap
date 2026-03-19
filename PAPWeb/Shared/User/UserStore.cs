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
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;

namespace PAP.Web.Shared.User
{
    public class UserStore(IdentityContext context, IdentityErrorDescriber? describer = null) : UserStore<ApplicationUser, ApplicationRole, IdentityContext,
        string, ApplicationUserClaim, ApplicationUserRoleTenant, ApplicationUserLogin, ApplicationUserToken, ApplicationRoleClaim>(context, describer)
    {
        private DbSet<ServicePrincipal> ServicePrincipals => Context.Set<ServicePrincipal>();

        public Task SetLastActiveAsync(ApplicationUser user, DateTimeOffset date)
        {
            user.LastActivityDate = date;
            return UpdateAsync(user);
        }

        public Task SetLanguageAsync(ApplicationUser user, string language)
        {
            user.Language = language;
            return UpdateAsync(user);
        }

        public Task SetLastLoginDateAsync(ApplicationUser user, DateTimeOffset date)
        {
            user.LastLoginDate = date;
            return UpdateAsync(user);
        }

        public async Task<IdentityResult> SetIsApprovedAsync(string userId)
        {
            var user = await Users.Where(u => u.Id == userId).FirstOrDefaultAsync();
            if (user is null)
                return IdentityResult.Failed(new IdentityError { Description = "Could not find user" });
            if (user.IsApproved)
                return IdentityResult.Failed(new IdentityError { Description = "User already approved" });

            user.IsApproved = true;
            return await UpdateAsync(user);
        }

        public Task SetPasswordAnswerHashed(ApplicationUser user, string hashedAnswer)
        {
            user.PasswordAnswer = hashedAnswer;

            return UpdateAsync(user);
        }

        public Task<string> GetPrefferredLanguageAsync(ApplicationUser user)
        {
            return Task.FromResult(string.IsNullOrEmpty(user?.Language) ? "de" : user.Language);
        }

        public async Task<ApplicationUser?> FindByADNameAsync(string adusername, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(adusername);

            return await Users.Where(u => u.ADUserName!.ToLower() == adusername.ToLower()).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<ServicePrincipal?> FindServicePrinipalAsync(string principalId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNullOrWhiteSpace(principalId);

            return await ServicePrincipals.FindAsync([principalId, cancellationToken], cancellationToken: cancellationToken);
        }

        /// <summary>
        ///
        /// </summary>
        protected DbSet<ApplicationUserRoleTenant> UserRoleTenant { get { return Context.Set<ApplicationUserRoleTenant>(); } }

        /// <summary>
        /// The key values are changed in that override to get a right response.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        protected override Task<ApplicationUserRoleTenant?> FindUserRoleAsync(string userId, string roleId, CancellationToken cancellationToken)
        {
            return UserRoleTenant.FindAsync([roleId, userId], cancellationToken).AsTask();
        }
    }
}