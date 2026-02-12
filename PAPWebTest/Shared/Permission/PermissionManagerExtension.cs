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

using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;

namespace PAP.Web.Test.Shared.Permission
{
    public static class PermissionManagerExtension
    {
        public static async Task<bool> DBContextInitialized(IdentityContext context)
        {
            var created = await context.Database.EnsureCreatedAsync();
            await context.Tenants.AddAsync(new ApplicationTenant() { Id = "Test", Name = "T1" });
            await context.SaveChangesAsync();

            return await Task.FromResult(created);
        }
    }
}