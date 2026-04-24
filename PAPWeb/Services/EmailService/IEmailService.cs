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

using PAP.Web.Models.ViewModels.Email;

namespace PAP.Web.Services.EmailService
{
    public interface IEmailService
    {
        public Task<bool> SendEmailAsync(string email, string templateName, SendEmailModel model);

        public Task WelcomeAndComfirmAsync(string email, string link);
        public Task WelcomeAndComfirmManualAsync(string email, string link);
        public Task WelcomeAsync(string email);
        public Task WelcomeManualAsync(string email);
        public Task ConfirmEmailChangeAsync(string email, string link);
        public Task ForgotPasswordAsync(string email, string link);
        public Task TwoFactorSignInAsync(string email, string link);

        public Task AccountApprovedAsync(string email);
        public Task InformAboutNewUserAsync(string username, string email);

        public Task ProjectCreatedAsync(string projectName, string publicId, string email);
        public Task InformCoordProjectCreatedAsync(string projectName, string publicId, string email);
        public Task InformInternalPIProjectCreatedAsync(string projectName, string piName, string publicId, string email);
        public Task InformPIProjectCreatedAsync(string projectName, string piName, string publicId, string email);
        public Task ProjectEditedAsync(string projectName, string publicId, string email);
        public Task InformCoordProjectEditedAsync(string projectName, string publicId, string email);
        public Task ProjectStatusChangedAsync(string projectName, string status, string publicId, string email);
        public Task ProjectChangeNeededAsync(string projectName, string publicId, string reason, string email);
        public Task ProjectRejectedAsync(string projectName, string publicId, string reason, string email);
        public Task ProjectReopenedAsync(string projectName, string publicId, string email);

        public Task InviteCoordinatorProjectAsync(string projectName, string publicId, string email);
        public Task InformCommitteeProjectCorrectionAsync(string projectName, string publicId, string email);
        public Task InviteCommitteeAsync(string projectName, string publicId, string email);
        public Task CommitteeVotedAsync(string projectName, string publicId, string committeName, string email);
        public Task MentionedCommitteeAsync(string projectName, string publicId, string committeName, string email);
        public Task AllCommitteeVotedAsync(string projectName, string publicId, string email);
        public Task RemindCommitteeAsync(string projectName, string publicId, string email);
    }
}