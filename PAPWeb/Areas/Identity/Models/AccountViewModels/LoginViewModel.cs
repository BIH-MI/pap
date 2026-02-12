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
using PAP.Resources;
using PAP.Web.Validators;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Areas.Identity.Models.AccountViewModels
{
    public class LoginViewModel
    {
        [Required]
        [Remote(action: "ValidateUsernameOrEmail", controller: "Account", ErrorMessageResourceName = "ADUsernameRequired", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        [Display(Name = "EmailOrUsernameShort", ResourceType = typeof(Resource))]
        public string Email { get; set; } = default!;

        [RequiredIfValue(nameof(IsLogin), true, ErrorMessageResourceName = "RequiredAttribute", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        [RequiredIfValue(nameof(IsRegistration), true, ErrorMessageResourceName = "RequiredAttribute", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        [Display(Name = "Password", ResourceType = typeof(Resource))]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;

        [DataType(DataType.Password)]
        [Display(Name = "ConfirmPassword")]
        // [RequiredIfValue(nameof(IsRegistration), true, ErrorMessageResourceName = "RequiredAttribute", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        [CompareIfMulti(nameof(Password), [nameof(IsRegistration), nameof(Organisational)], ["true", "false"], ErrorMessageResourceName = "PasswordRepeatNotMatch", ErrorMessageResourceType = typeof(Resource))]
        public string ConfirmPassword { get; set; } = default!;

        [HiddenInput]
        public bool IsLogin { get; set; }

        [HiddenInput]
        public bool IsRegistration { get; set; }

        [HiddenInput]
        public bool Organisational { get; set; }

        [Display(Name = "RememberMe", ResourceType = typeof(Resource))]
        public bool RememberMe { get; set; }
    }
}