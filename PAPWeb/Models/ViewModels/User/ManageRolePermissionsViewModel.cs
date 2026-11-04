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
    public class ManageRolePermissionsViewModel
    {
        public string RoleName { get; set; }

        [Display(Name = "Permissions", ResourceType = typeof(Resources.Resource))]
        public List<RolePermissionsViewModel> RolePermissions { get; set; }
    }

    public class RolePermissionsViewModel
    {
        public string PermissionName { get; set; }
        public string Resource => PAP.Web.Shared.Authorization.PAPPermissions.ResourceOf(PermissionName);
        public bool Selected { get; set; }
    }
}