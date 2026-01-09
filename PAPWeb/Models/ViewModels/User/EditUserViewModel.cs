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


using Microsoft.AspNetCore.Mvc;
using PAP.Domain.Models.PAP.User;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.User
{
    public class EditUserViewModel
    {
        public string Id { get; set; }
        [Display(Name = "Approved")]
        public bool IsApproved { get; set; }

        [Display(Name = "ADUserName")]
        public string ADUserName { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "EmailConfirmed")]
        public bool EmailConfirmed { get; set; }

        [Display(Name = "LockoutEnd")]
        public DateTimeOffset? LockoutEnd { get; set; }

        [Display(Name = "LockoutEnabled")]
        public bool LockoutEnabled { get; set; }

        [Display(Name = "AccessFailedCount")]
        public int AccessFailedCount { get; set; }

        [Display(Name = "LockoutPermanent")]
        public bool LockoutPermanent { get; set; }

        [Display(Name = "Language")]
        public string? Language { get; set; }

        [Display(Name = "TwoFactorAuthentication")]
        public bool TwoFactorEnabled { get; set; }

        [Display(Name = "AcademicTitle")]
        public AcademicTitle AcademicTitle { get; set; }

        [Display(Name = "Firstname")]
        public string FirstName { get; set; }

        [Display(Name = "Lastname")]
        public string LastName { get; set; }
    }
}