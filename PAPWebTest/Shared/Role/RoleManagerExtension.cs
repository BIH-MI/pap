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
using Microsoft.Extensions.Logging;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Role;
using System.Diagnostics.CodeAnalysis;

namespace PAP.Web.Test.Shared.Role
{
    public static class RoleManagerExtension
    {
        public static RoleManager CreateFromContext(IdentityContext context)
        {
            return new RoleManager(
                new RoleStore<ApplicationRole>(context),
                [new RoleValidator<ApplicationRole>(null)],
                new CustomKeyNormalizer(),
                new IdentityErrorDescriber(),
                new Logger<RoleManager>(new LoggerFactory()));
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