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

using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Permission;
using UserModels = PAP.Domain.Models.PAP.User;

namespace PAP.Web.Shared.Projects
{
    /// <summary>
    /// Persons that may be assigned as coordinators of a project in a tenant (V05). One rule for the selection
    /// list and the POST: active, approved account with the coordinator permission in exactly this tenant.
    /// </summary>
    public class CoordinatorEligibility(PermissionManager permissionManager, Person.PersonManager personManager)
    {
        public async Task<List<UserModels.Person>> GetEligibleAsync(string tenantId)
        {
            var users = await permissionManager.GetUsersForPermission(LegacyPermissions.UpdateAllStatus, tenantId);

            var persons = new List<UserModels.Person>();
            foreach (var user in users.Where(u => u.IsApproved && !u.IsLockedOutPermanent))
            {
                if (await personManager.GetByUserIdAsync(user.Id) is { } person)
                    persons.Add(person);
            }

            return persons;
        }
    }
}
