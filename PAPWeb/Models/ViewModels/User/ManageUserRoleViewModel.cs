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

using PAP.Domain.Models.Identity;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.User
{
    public class ManageUserRoleViewModel
    {
        public string UserId { get; set; }
        public string? UserName { get; set; }

        [Display(Name = "Tenants", ResourceType = typeof(Resources.Resource))]
        public List<TenantRoleItem> Tenants { get; set; } = [];

        [Display(Name = "Roles", ResourceType = typeof(Resources.Resource))]
        public List<RoleOption> AvailableRoles { get; set; } = []; // all roles

        /// <summary>Roles the current user may assign; the others are shown only where already assigned, locked.</summary>
        public HashSet<string> AssignableRoleIds { get; set; } = [];
    }

    public class TenantRoleItem
    {
        public string TenantId { get; set; } = default!;
        public string TenantName { get; set; } = default!;
        public List<string> SelectedRoleIds { get; set; } = []; // selected roles
    }

    public class RoleOption
    {
        public string RoleId { get; set; } = default!;
        public string RoleName { get; set; } = default!;
    }
}