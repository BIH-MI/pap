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

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using PAP.Resources;

namespace PAP.Web.Shared.User
{
    public static class IdentityMessages
    {
        /// <summary>
        /// Neutral message for an e-mail address that cannot be used (e.g. it belongs to another account);
        /// it does not reveal whether an account exists. Falls back to the neutral "data not valid" text
        /// if a resource set (e.g. a branding package) does not contain the key yet.
        /// </summary>
        public static string EmailAlreadyInUse(IStringLocalizer<Resource> localizer)
        {
            var message = localizer["EmailAlreadyInUse"];
            return message.ResourceNotFound ? localizer["DataNotValid"] : message;
        }

        /// <summary>True if the identity result failed because the e-mail (= user name) is already taken.</summary>
        public static bool IsDuplicateEmail(IdentityResult result) =>
            result.Errors.Any(e => e.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName));
    }
}
