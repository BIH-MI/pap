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
    public class UserViewModel
    {
        public string Id { get; set; }
        [Display(Name = "Active", ResourceType = typeof(Resources.Resource))]
        public bool IsActive { get; set; }
        [Display(Name = "Approved", ResourceType = typeof(Resources.Resource))]
        public bool IsApproved { get; set; }
        [Display(Name = "TheLogin", ResourceType = typeof(Resources.Resource))]
        public string ADUserName { get; set; }
        public string Email { get; set; }
        public bool IsLockedOutPermanent { get; set; }

        [Display(Name = "UserRoleTenant", ResourceType = typeof(Resources.Resource))]
        public IDictionary<string, string[]> UserRoleTenants { get; set; }
    }
}