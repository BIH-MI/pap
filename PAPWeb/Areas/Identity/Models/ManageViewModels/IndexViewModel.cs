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

using Microsoft.AspNetCore.Mvc.ModelBinding;
using PAP.Resources;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Areas.Identity.Models.ManageViewModels
{
    public class IndexViewModel
    {
        public MasterdataViewModel Masterdata { get; set; }

        [Required(ErrorMessageResourceName = "RequiredField", ErrorMessageResourceType = typeof(Resource))]
        [Display(Name = "Email")]
        public string Email { get; set; }

        public ChangePasswordViewModel Password { get; set; }

        [Display(Name = "UserRoleTenant", ResourceType = typeof(Resources.Resource))]
        public IDictionary<string, string[]> UserRoleTenants { get; set; }

        [Display(Name = "TwoFactorAuthentication")]
        public bool TwoFactor { get; set; }

        public bool AuthenticatorApp { get; set; }

        public bool HasAuthenticator { get; set; }

        [DataType(DataType.Text)]
        [Display(Name = "VerificationCode")]
        public string Code { get; set; }

        [BindNever]
        public string SharedKey { get; set; }

        [BindNever]
        public string AuthenticatorUri { get; set; }

        public int RecoveryCodesLeft { get; set; }
    }
}