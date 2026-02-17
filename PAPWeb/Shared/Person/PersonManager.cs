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
using PAP.Domain.Models.PAP.User;
using PAP.Web.Shared.Common;
using UserModels = PAP.Domain.Models.PAP.User;

namespace PAP.Web.Shared.Person
{
    public class PersonManager(IServiceScopeFactory scopeFactory = default!) : ManagerBase<PAPContext, PersonStore>(scopeFactory)
    {
        public async Task<UserModels.Person> AddAsync(UserModels.Person person)
        {
            ThrowIfDisposed();
            person.LastUpdated = DateTime.UtcNow;
            return await Store.AddAsync(person);
        }

        public async Task<UserModels.Person> UpdateAsync(UserModels.Person person)
        {
            ThrowIfDisposed();
            person.LastUpdated = DateTime.UtcNow;
            return await Store.UpdateAsync(person);
        }

        public async Task<UserModels.Person?> GetByUserAsync(ApplicationUser user)
        {
            ThrowIfDisposed();
            return await Store.GetByUserAsync(user);
        }

        public async Task<UserModels.Person?> GetByUserIdAsync(string userId)
        {
            ThrowIfDisposed();
            return await Store.GetByUserIdAsync(userId);
        }

        public async Task<UserModels.Person?> GetByEmailAsync(string email)
        {
            ThrowIfDisposed();
            return await Store.GetByEmailAsync(email);
        }

        public async Task<UserModels.Person?> GetByPersonIdAsync(int personId)
        {
            ThrowIfDisposed();
            return await Store.GetByPersonIdAsync(personId);
        }

        public async Task<bool> AddPersonLabelAsync(int personId, string labelText, LabelType labelType, int? projectId)
        {
            ThrowIfDisposed();
            return await Store.AddPersonLabelAsync(personId, labelText, labelType, projectId);
        }

        public async Task<bool> DeletePersonLabelAsync(int personId, string labelText, LabelType labelType, int? projectId)
        {
            ThrowIfDisposed();
            return await Store.DeletePersonLabelAsync(personId, labelText, labelType, projectId);
        }

        public async Task<bool> ChangeEmailByUserIdAsync(string userId, string email)
        {
            ThrowIfDisposed();
            return await Store.ChangeEmailByUserIdAsync(userId, email);
        }

        public async Task<bool> ChangePhoneNumberByUserIdAsync(string userId, string phoneNumber)
        {
            ThrowIfDisposed();
            return await Store.ChangePhoneNumberByUserIdAsync(userId, phoneNumber);
        }

        public async Task<PersonList?> GetGremiumListAsync(int? id = null)
        {
            ThrowIfDisposed();
            return await Store.GetGremiumListAsync(id);
        }
        public async Task<List<PersonList>> GetAllGremiumListAsync(params string[] tenants)
        {
            ThrowIfDisposed();
            return await Store.GetAllGremiumListAsync(tenants);
        }

        public async Task<PersonList?> UpdateGremiumListAsync(int id, string name, int[] memberIds)
        {
            ThrowIfDisposed();
            return await Store.UpdateGremiumListAsync(id, name, memberIds);
        }

        public async Task<bool> DeleteGremiumListAsync(int id)
        {
            ThrowIfDisposed();
            return await Store.DeleteGremiumListAsync(id);
        }

        public async Task<PersonList?> FindCommitteeListByNameAsync(string name)
        {
            ThrowIfDisposed();
            return await Store.FindCommitteeListByNameAsync(name);
        }

        public async Task<PersonList> CreateGremiumListAsync(string name, int[] members, string tenantId)
        {
            ThrowIfDisposed();
            return await Store.CreateGremiumListAsync(name, members, tenantId);
        }
    }
}