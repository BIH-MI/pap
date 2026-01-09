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

namespace PAP.Web.Models.ViewModels.Tenant
{
    public class ManageUserTenantViewModel
    {
        public string UserId { get; set; }
        public string? UserName { get; set; }
        [Display(Name = "Tenant")]
        public List<UserTenantsViewModel> UserTenants { get; set; }
    }

    public class UserTenantsViewModel
    {
        public string TenantName { get; set; }
        public bool Selected { get; set; }
    }
}