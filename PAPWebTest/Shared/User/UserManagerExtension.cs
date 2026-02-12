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
using Microsoft.Extensions.Logging;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.User;
using System.Diagnostics.CodeAnalysis;

namespace PAP.Web.Test.Shared.User
{
    public static class UserManagerExtension
    {
        public static UserManager CreateFromContext(IdentityContext context)
        {
            return new UserManager(
                new UserStore(context),
                null,
                new PasswordHasher<ApplicationUser>(),
                null,
                null,
                new CustomKeyNormalizer(),
                new IdentityErrorDescriber(),
                null,
                new Logger<UserManager>(new LoggerFactory()),
                null);
        }

        public static async Task<bool> DBContextInitialized(IdentityContext context)
        {
            var created = await context.Database.EnsureCreatedAsync();
            await context.Tenants.AddAsync(new ApplicationTenant() { Id = "Test", Name = "T1" });
            await context.SaveChangesAsync();

            return await Task.FromResult(created);
        }
    }

    public class CustomKeyNormalizer : ILookupNormalizer
    {
        [return: NotNullIfNotNull(nameof(email))]
        public string? NormalizeEmail(string? email)
        {
            return email is null ? null : email!.ToUpper();
        }

        [return: NotNullIfNotNull(nameof(name))]
        public string? NormalizeName(string? name)
        {
            return name is null ? null : name!.ToUpper();
        }
    }

}