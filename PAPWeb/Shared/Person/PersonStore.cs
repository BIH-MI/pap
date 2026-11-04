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

using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Shared.Common;
using UserModels = PAP.Domain.Models.PAP.User;

namespace PAP.Web.Shared.Person
{
    public class PersonStore(PAPContext context) : StoreBase<PAPContext>(context)
    {
        private DbSet<UserModels.Person> Persons => Context.Set<UserModels.Person>();
        private DbSet<PersonList> PersonLists => Context.Set<PersonList>();
        private DbSet<Project> Projects => Context.Set<Project>();

        public async Task<UserModels.Person> AddAsync(UserModels.Person person, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ArgumentNullException.ThrowIfNull(person);

            var entry = Persons.Add(person);
            await SaveChangesAsync(cancellationToken);

            return entry.Entity;
        }

        public async Task<UserModels.Person> UpdateAsync(UserModels.Person person, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ArgumentNullException.ThrowIfNull(person);

            var entry = Persons.Update(person);
            await SaveChangesAsync(cancellationToken);

            return entry.Entity;
        }

        public async Task<UserModels.Person?> GetByUserAsync(ApplicationUser user)
        {
            ArgumentNullException.ThrowIfNull(user);

            return await GetByUserIdAsync(user.Id);
        }

        public async Task<UserModels.Person?> GetByUserIdAsync(string principalId)
        {
            ArgumentNullException.ThrowIfNull(principalId);

            return await Persons.FirstOrDefaultAsync(p => p.PrincipalId == principalId);
        }

        public async Task<List<UserModels.Person>> GetByUserIdsAsync(IReadOnlyCollection<string> principalIds)
        {
            ArgumentNullException.ThrowIfNull(principalIds);

            return await Persons.Where(p => principalIds.Contains(p.PrincipalId)).ToListAsync();
        }

        public async Task<UserModels.Person?> GetByEmailAsync(string email)
        {
            return email is null ? throw new ArgumentNullException(nameof(email)) : await Persons.FirstOrDefaultAsync(p => p.Email == email);
        }

        public async Task<UserModels.Person?> GetByPersonIdAsync(int personId)
        {
            return await Persons.FindAsync(personId);
        }

        public async Task<(PrincipalType PrincipalType, string PrincipalId)?> GetPrincipalReferenceByPersonIdAsync(
            string personId,
            CancellationToken cancellationToken = default)
        {
            var person = await Persons
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.PrincipalId == personId, cancellationToken);

            if (person is null)
            {
                return null;
            }

            return (person.PrincipalType, person.PrincipalId);
        }

        public async Task<bool> AddPersonLabelAsync(int personId, string labelText, LabelType labelType, int? projectId)
        {
            if (personId <= 0)
                throw new ArgumentException("personId must be greater than zero.", nameof(personId));


            var person = await Persons.FindAsync(personId) ?? throw new ArgumentNullException($"Person with Id {personId} not found.");

            if (projectId != null)
            {
                var exists = await Projects.AnyAsync(p => p.ID == projectId);
                if (!exists)
                    throw new ArgumentNullException($"Project with Id {projectId} not found.");
            }

            person.PersonLabels.Add(new PersonLabel() { Label = labelText, LabelType = labelType, ProjectID = projectId });

            return await SaveChangesAsync() > 0;
        }

        public async Task<bool> DeletePersonLabelAsync(int personId, string labelText, LabelType labelType, int? projectId)
        {
            if (personId <= 0)
                throw new ArgumentException("personId must be greater than zero.", nameof(personId));


            var person = await Persons.FindAsync(personId) ?? throw new ArgumentNullException($"Person with Id {personId} not found.");

            if (projectId != null)
            {
                var exists = await Projects.AnyAsync(p => p.ID == projectId);
                if (!exists)
                    throw new ArgumentNullException($"Project with Id {projectId} not found.");
            }

            var personLabel = person.PersonLabels.FirstOrDefault(p => p.Label == labelText && p.LabelType == labelType);
            if (personLabel != null)
            {
                person.PersonLabels.Remove(personLabel);
            }

            return await SaveChangesAsync() > 0;
        }

        public async Task<bool> ChangeEmailByUserIdAsync(string userId, string email, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(userId);

            ArgumentNullException.ThrowIfNull(email);

            var person = await Persons.FirstOrDefaultAsync(p => p.PrincipalId.Equals(userId), cancellationToken: cancellationToken) ?? throw new ArgumentNullException($"Person with Id {userId} not found.");
            person.Email = email;

            return await SaveChangesAsync(cancellationToken) == 1;
        }

        public async Task<bool> ChangePhoneNumberByUserIdAsync(string userId, string phoneNumber, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(userId);

            var person = await Persons.FirstOrDefaultAsync(p => p.PrincipalId.Equals(userId), cancellationToken: cancellationToken) ?? throw new ArgumentNullException($"Person with Id {userId} not found.");
            person.TelephoneNumber = phoneNumber;

            return await SaveChangesAsync(cancellationToken) == 1;
        }

        public async Task<PersonList?> GetGremiumListAsync(int? id)
        {
            return await PersonLists
                .Where(pl => pl.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<PersonList>> GetAllGremiumListAsync(params string[] tenants)
        {
            if (tenants.Length != 0)
            {
                return await PersonLists.Where(pl => tenants.Contains(pl.TenantId)).ToListAsync();
            }
            return await PersonLists.ToListAsync();
        }

        public async Task<PersonList?> UpdateGremiumListAsync(int id, string name, int[] mmeberIds)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(name);

            var list = await GetGremiumListAsync(id);

            if (list != null)
            {
                list.Name = name;
                list.Members.Clear();

                foreach (var member in mmeberIds)
                {
                    var newMember = await Persons.FindAsync(member);
                    if (newMember != null)
                    {
                        list.Members.Add(newMember);
                    }
                }

                var entity = PersonLists.Update(list);
                await SaveChangesAsync();

                return entity.Entity;
            }

            return null;
        }

        public async Task<PersonList?> FindCommitteeListByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return await PersonLists
                .AsNoTracking()
                .FirstOrDefaultAsync(pl => pl.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Creats a new PersonList. The user has to be aware, that the persons to add are in the same tenant
        /// </summary>
        /// <param name="name"></param>
        /// <param name="members"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public async Task<PersonList> CreateGremiumListAsync(string name, int[] members, string tenantId)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(name);
            ArgumentNullException.ThrowIfNullOrEmpty(tenantId);

            var lst = new PersonList() { Name = name, TenantId = tenantId };
            foreach (var member in members)
            {
                var newMember = await Persons.FindAsync(member);
                if (newMember != null)
                {
                    lst.Members.Add(newMember);
                }
            }

            var entry = await PersonLists.AddAsync(lst);
            await SaveChangesAsync();

            return entry.Entity;
        }

        public async Task<bool> DeleteGremiumListAsync(int id)
        {
            var list = await PersonLists.FindAsync(id);

            if (list != null)
            {
                PersonLists.Remove(list);
                await SaveChangesAsync();

                return true;
            }

            return false;
        }
    }
}