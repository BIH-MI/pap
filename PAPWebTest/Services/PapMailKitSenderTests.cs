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

using System.Text;
using FluentEmail.Core;
using FluentEmail.Core.Models;
using Microsoft.Extensions.Logging.Abstractions;
using MimeKit;
using PAP.Web.Services.EmailService;

namespace PAP.Web.Test.Services
{
    /// <summary>
    /// The own MailKit 4 sender replaces FluentEmail.MailKit, which fails at runtime with MailKit 4.
    /// </summary>
    public sealed class PapMailKitSenderTests : IDisposable
    {
        private readonly string pickupDirectory = Path.Combine(Path.GetTempPath(), $"pap-mail-{Guid.NewGuid():N}");

        public void Dispose()
        {
            if (Directory.Exists(pickupDirectory))
                Directory.Delete(pickupDirectory, true);
        }

        private static IFluentEmail NewEmail() => new Email("portal@example.org", "Portal")
            .To("requester@example.org", "Requester")
            .CC("coordinator@example.org")
            .Subject("Project submitted")
            .Body("<p>Your project was submitted.</p>", true)
            .PlaintextAlternativeBody("Your project was submitted.")
            .Attach(new Attachment
            {
                Filename = "summary.txt",
                ContentType = "text/plain",
                Data = new MemoryStream(Encoding.UTF8.GetBytes("summary"))
            });

        [Fact]
        public async Task PickupDirectory_ReceivesTheCompleteMessage()
        {
            var sender = new PapMailKitSender(new PapMailKitSender.Settings { UsePickupDirectory = true, PickupDirectory = pickupDirectory },
                NullLogger<PapMailKitSender>.Instance);

            var response = await sender.SendAsync(NewEmail());

            Assert.True(response.Successful, string.Join(";", response.ErrorMessages));
            var file = Assert.Single(Directory.GetFiles(pickupDirectory, "*.eml"));
            var message = await MimeMessage.LoadAsync(file);
            Assert.Equal("Project submitted", message.Subject);
            Assert.Equal("portal@example.org", message.From.Mailboxes.Single().Address);
            Assert.Equal("Portal", message.From.Mailboxes.Single().Name);
            Assert.Equal("requester@example.org", message.To.Mailboxes.Single().Address);
            Assert.Equal("coordinator@example.org", message.Cc.Mailboxes.Single().Address);
            Assert.Contains("Your project was submitted.", message.HtmlBody);
            Assert.Equal("Your project was submitted.", message.TextBody?.Trim());
            Assert.Equal("summary.txt", Assert.Single(message.Attachments).ContentDisposition.FileName);
        }

        [Fact]
        public async Task UnreachableServer_IsReportedWithoutException()
        {
            // nothing listens on port 1 of the loopback interface
            var sender = new PapMailKitSender(new PapMailKitSender.Settings { Server = "127.0.0.1", Port = 1 },
                NullLogger<PapMailKitSender>.Instance);

            var response = await sender.SendAsync(NewEmail());

            Assert.False(response.Successful);
            Assert.NotEmpty(response.ErrorMessages);
        }
    }
}

namespace PAP.Web.Test.Integration
{
    using FluentEmail.Core.Interfaces;
    using Microsoft.Extensions.DependencyInjection;
    using PAP.Web.Test.Integration.Infrastructure;

    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class MailSenderRegistrationTests(IntegrationFixture fixture)
    {
        [Fact]
        public void Application_UsesTheMailKit4Sender()
        {
            using var scope = fixture.Factory.Services.CreateScope();

            Assert.IsType<PapMailKitSender>(scope.ServiceProvider.GetRequiredService<ISender>());
        }
    }
}
