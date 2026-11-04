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

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using PAP.Web.Models.ViewModels.Email;
using PAP.Web.Services.EmailService;
using PAP.Web.Services.Ldap;
using PAP.Web.Services.Worker;

namespace PAP.Web.Test.Integration.Infrastructure
{
    public record SentEmail(string Kind, string Recipient);

    /// <summary>Records every mail instead of sending it, so tests can assert "no side effect".</summary>
    public class RecordingEmailService : IEmailService
    {
        private readonly ConcurrentQueue<SentEmail> sent = new();

        public IReadOnlyCollection<SentEmail> Sent => [.. sent];

        public IReadOnlyCollection<SentEmail> SentTo(string recipient) =>
            [.. sent.Where(m => string.Equals(m.Recipient, recipient, StringComparison.OrdinalIgnoreCase))];

        private Task Record(string recipient, [CallerMemberName] string kind = "")
        {
            sent.Enqueue(new SentEmail(kind, recipient));
            return Task.CompletedTask;
        }

        public Task<bool> SendEmailAsync(string email, string templateName, SendEmailModel model)
        {
            sent.Enqueue(new SentEmail(templateName, email));
            return Task.FromResult(true);
        }

        public Task WelcomeAndComfirmAsync(string email, string link) => Record(email);
        public Task WelcomeAndComfirmManualAsync(string email, string link) => Record(email);
        public Task WelcomeAsync(string email) => Record(email);
        public Task WelcomeManualAsync(string email) => Record(email);
        public Task ConfirmEmailChangeAsync(string email, string link) => Record(email);
        public Task ForgotPasswordAsync(string email, string link) => Record(email);
        public Task TwoFactorSignInAsync(string email, string link) => Record(email);
        public Task AccountApprovedAsync(string email) => Record(email);
        public Task InformAboutNewUserAsync(string username, string email) => Record(email);
        public Task ProjectCreatedAsync(string projectName, string publicId, string email) => Record(email);
        public Task InformCoordProjectCreatedAsync(string projectName, string publicId, string email) => Record(email);
        public Task InformInternalPIProjectCreatedAsync(string projectName, string piName, string publicId, string email) => Record(email);
        public Task InformPIProjectCreatedAsync(string projectName, string piName, string publicId, string email) => Record(email);
        public Task ProjectEditedAsync(string projectName, string publicId, string email) => Record(email);
        public Task InformCoordProjectEditedAsync(string projectName, string publicId, string email) => Record(email);
        public Task ProjectStatusChangedAsync(string projectName, string status, string publicId, string email) => Record(email);
        public Task ProjectChangeNeededAsync(string projectName, string publicId, string reason, string email) => Record(email);
        public Task ProjectRejectedAsync(string projectName, string publicId, string reason, string email) => Record(email);
        public Task ProjectReopenedAsync(string projectName, string publicId, string email) => Record(email);
        public Task InviteCoordinatorProjectAsync(string projectName, string publicId, string email) => Record(email);
        public Task InformCommitteeProjectCorrectionAsync(string projectName, string publicId, string email) => Record(email);
        public Task InviteCommitteeAsync(string projectName, string publicId, string email) => Record(email);
        public Task CommitteeVotedAsync(string projectName, string publicId, string committeName, string email) => Record(email);
        public Task MentionedCommitteeAsync(string projectName, string publicId, string committeName, string email) => Record(email);
        public Task AllCommitteeVotedAsync(string projectName, string publicId, string email) => Record(email);
        public Task RemindCommitteeAsync(string projectName, string publicId, string email) => Record(email);
    }

    /// <summary>LDAP without directory: no organisational accounts unless a test registers one.</summary>
    public class FakeLdapService : ILdapService
    {
        public const string Domain = "org.pap.test";

        private static readonly ConcurrentDictionary<string, (LdapUser User, string Password)> Accounts = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Registers an organisational account with the e-mail <c>{username}@{Domain}</c>.</summary>
        public static LdapUser Register(string username, string password)
        {
            var user = new LdapUser { Username = username, Email = $"{username}@{Domain}", FirstName = "Org", LastName = username };
            Accounts[username] = (user, password);
            return user;
        }

        public Task<bool> Authenticate(string username, string password) =>
            Task.FromResult(Accounts.TryGetValue(username, out var a) && a.Password == password);

        public Task<LdapUser?> SearchUserByEmailAsync(string email) =>
            Task.FromResult(Accounts.Values.Select(a => a.User).FirstOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)));

        public Task<LdapUser?> SearchUserByUsernameAsync(string username) =>
            Task.FromResult(Accounts.TryGetValue(username, out var a) ? a.User : null);

        public bool IsEmailFromAllowedDomain(string email) => email.EndsWith("@" + Domain, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Worker admin API without network; records the control calls.</summary>
    public class FakeWorkerAdminClient : IWorkerAdminClient
    {
        public bool Paused { get; private set; }
        public int ControlCalls { get; private set; }

        public bool IsConfigured => true;

        public Task<WorkerStatus> GetStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new WorkerStatus(true, Paused));

        public Task<bool> PauseAsync(CancellationToken cancellationToken = default)
        {
            ControlCalls++;
            Paused = true;
            return Task.FromResult(true);
        }

        public Task<bool> ResumeAsync(CancellationToken cancellationToken = default)
        {
            ControlCalls++;
            Paused = false;
            return Task.FromResult(true);
        }
    }
}
