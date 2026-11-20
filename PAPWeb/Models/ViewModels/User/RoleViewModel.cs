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

using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.User
{
    public class RoleViewModel
    {
        public string Id { get; set; }

        [Display(Name = "Name", ResourceType = typeof(Resources.Resource))]
        public string Name { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Resource))]
        public string Description { get; set; }

        [Display(Name = "Permissions", ResourceType = typeof(Resources.Resource))]
        public IEnumerable<string> RolePermissions { get; set; }

        [Display(Name = "AssignmentLevel", ResourceType = typeof(Resources.Resource))]
        public PAP.Domain.Models.Identity.RoleAssignmentLevel AssignmentLevel { get; set; }

        /// <summary>Standard role closest to the permissions of the role; set by the controller.</summary>
        public PAP.Web.Shared.Authorization.StandardRolePermissions.Match? StandardRoleMatch { get; set; }
    }
}