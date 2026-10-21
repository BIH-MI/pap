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
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Claims;

namespace PAP.Domain.Models.Identity
{
    [Index(nameof(ADUserName), IsUnique = true)]
    public class ApplicationUser : IdentityUser<string>
    {
        /// <summary>
        ///
        /// </summary>
        public DateTimeOffset DateCreated { get; set; }

        /// <summary>
        ///
        /// </summary>
        public DateTimeOffset? UpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        public virtual ApplicationUser? UpdatedBy { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? UpdatedById { get; set; }

        /// <summary>
        ///
        /// </summary>
        public DateTimeOffset? LastActivityDate { get; set; }

        /// <summary>
        ///
        /// </summary>
        public DateTimeOffset? LastLoginDate { get; set; }

        /// <summary>
        ///
        /// </summary>
        public DateTimeOffset? LastPasswordChangedDate { get; set; }

        /// <summary>
        ///
        /// </summary>
        public string? PasswordQuestion { get; set; }

        /// <summary>
        ///
        /// </summary>
        public string? PasswordAnswer { get; set; }

        /// <summary>
        /// Gets a value indicating if a user is active within 5 minutes.
        /// </summary>
        [NotMapped]
        public bool IsActive => LastActivityDate.HasValue && (DateTimeOffset.UtcNow - LastActivityDate.Value).TotalMinutes < 5;

        /// <summary>
        ///
        /// </summary>
        public bool IsApproved { get; set; }

        /// <summary>
        /// System administrator: manages global roles, role permissions and system functions in all tenants.
        /// Grants no project rights. Set by bootstrap or by another system administrator.
        /// </summary>
        public bool IsSystemAdmin { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? TwoFactorMethod { get; set; }

        /// <summary>
        ///
        /// </summary>
        public virtual ICollection<ApplicationUserRoleTenant> UserRoleTenants { get; private set; }

        /// <summary>
        ///
        /// </summary>
        public virtual ICollection<PreviousPassword> PreviousUserPasswords { get; set; }

        /// <summary>
        ///
        /// </summary>
        public string? Language { get; set; }

        [ProtectedPersonalData]
        [Display(Name = "UserName")]
        public override string UserName { get => base.Email; set { base.UserName = base.Email = value; } }

        [ProtectedPersonalData]
        [Display(Name = "Email")]
        public override string Email { get => base.Email; set { base.Email = base.UserName = value; } }

        [ProtectedPersonalData]
        [Display(Name = "ADUserName")]
        public string? ADUserName { get; set; }

        [NotMapped]
        public bool IsLockedOutPermanent
        {
            get => LockoutEnd == DateTimeOffset.MaxValue;

            set => LockoutEnd = value
                ? DateTimeOffset.MaxValue
                : null;
        }

        public virtual ICollection<ApplicationUserClaim> Claims { get; set; }
        public virtual ICollection<ApplicationUserLogin> Logins { get; set; }
        public virtual ICollection<ApplicationUserToken> Tokens { get; set; }

        public ApplicationUser() : base()
        {
            PreviousUserPasswords = new HashSet<PreviousPassword>();
            Claims = new HashSet<ApplicationUserClaim>();
            Logins = new HashSet<ApplicationUserLogin>();
            Tokens = new HashSet<ApplicationUserToken>();
            UserRoleTenants = new HashSet<ApplicationUserRoleTenant>();
            Id = Guid.NewGuid().ToString();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="manager"></param>
        /// <returns></returns>
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            return new ClaimsIdentity(await manager.GetClaimsAsync(this), "ApplicationCookie");
        }
    }
}