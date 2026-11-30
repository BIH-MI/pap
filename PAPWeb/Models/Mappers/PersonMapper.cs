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

using PAP.Domain.Models.PAP.User;
using PAP.Web.Models.ViewModels.User;
using Riok.Mapperly.Abstractions;

namespace PAP.Web.Models.Mappers
{
    /// <summary>Person data (name, title, e-mail) of users and committee members.</summary>
    [Mapper]
    public static partial class PersonMapper
    {
        /// <summary>Select list entries: person id and full name.</summary>
        public static Dictionary<int, string> ToOptions(IEnumerable<Person> persons)
            => SelectOptions.Of(persons, p => p.ID, p => p.FullName);

        /// <summary>Adds the person data to the details of the corresponding user.</summary>
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.Id))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.DateCreated))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.UpdatedAt))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.LastActivityDate))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.LastLoginDate))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.IsActive))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.IsApproved))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.ADUserName))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.UserName))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.EmailConfirmed))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.LockoutPermanent))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.LockoutEnd))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.LockoutEnabled))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.AccessFailedCount))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.Language))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.TwoFactorEnabled))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.Tenants))]
        public static partial void AddToUserDetails(Person person, [MappingTarget] UserDetailsViewModel model);

        /// <summary>Adds the person data to the edit form of the corresponding user.</summary>
        [MapperIgnoreTarget(nameof(EditUserViewModel.Id))]
        [MapperIgnoreTarget(nameof(EditUserViewModel.IsApproved))]
        [MapperIgnoreTarget(nameof(EditUserViewModel.ADUserName))]
        [MapperIgnoreTarget(nameof(EditUserViewModel.EmailConfirmed))]
        [MapperIgnoreTarget(nameof(EditUserViewModel.LockoutPermanent))]
        [MapperIgnoreTarget(nameof(EditUserViewModel.LockoutEnd))]
        [MapperIgnoreTarget(nameof(EditUserViewModel.LockoutEnabled))]
        [MapperIgnoreTarget(nameof(EditUserViewModel.AccessFailedCount))]
        [MapperIgnoreTarget(nameof(EditUserViewModel.Language))]
        [MapperIgnoreTarget(nameof(EditUserViewModel.TwoFactorEnabled))]
        public static partial void AddToEditUser(Person person, [MappingTarget] EditUserViewModel model);

        /// <summary>Applies the person data of the user edit form (name, title, e-mail) to the stored person.</summary>
        [MapperIgnoreTarget(nameof(Person.ID))]
        [MapperIgnoreTarget(nameof(Person.TelephoneNumber))]
        [MapperIgnoreTarget(nameof(Person.LastUpdated))]
        [MapperIgnoreTarget(nameof(Person.PrincipalType))]
        [MapperIgnoreTarget(nameof(Person.PrincipalId))]
        [MapperIgnoreTarget(nameof(Person.Projects))]
        [MapperIgnoreTarget(nameof(Person.Votes))]
        [MapperIgnoreTarget(nameof(Person.PersonLabels))]
        [MapperIgnoreTarget(nameof(Person.LastReminder))]
        [MapperIgnoreTarget(nameof(Person.CommitteeComments))]
        [MapperIgnoreTarget(nameof(Person.UploadedFiles))]
        [MapperIgnoreTarget(nameof(Person.PrimaryCoordinatedProjects))]
        [MapperIgnoreTarget(nameof(Person.SecondaryCoordinatedProjects))]
        [MapperIgnoreTarget(nameof(Person.ProjectTimeline))]
        [MapperIgnoreTarget(nameof(Person.PersonList))]
        public static partial void UpdatePerson(EditUserViewModel model, [MappingTarget] Person person);
    }
}
