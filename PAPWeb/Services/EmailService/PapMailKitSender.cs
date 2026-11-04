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

using FluentEmail.Core;
using FluentEmail.Core.Interfaces;
using FluentEmail.Core.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace PAP.Web.Services.EmailService
{
    /// <summary>
    /// FluentEmail sender on MailKit 4. Replaces FluentEmail.MailKit 3.0.2, which is built against MailKit 2 and fails
    /// at runtime with MailKit 4 (MissingMethodException in MailTransport.SendAsync). Writes the message to the pickup
    /// directory or sends it by SMTP; failures are reported in the response, not thrown, like the replaced sender.
    /// </summary>
    public sealed class PapMailKitSender(PapMailKitSender.Settings settings, ILogger<PapMailKitSender> logger) : ISender
    {
        public sealed class Settings
        {
            public string Server { get; init; } = string.Empty;
            public int Port { get; init; }
            public string User { get; init; } = string.Empty;
            public string Password { get; init; } = string.Empty;
            public bool RequiresAuthentication { get; init; }
            public SecureSocketOptions SocketOptions { get; init; } = SecureSocketOptions.None;
            public bool UsePickupDirectory { get; init; }
            public string PickupDirectory { get; init; } = string.Empty;
        }

        public SendResponse Send(IFluentEmail email, CancellationToken? token = null) =>
            SendAsync(email, token).GetAwaiter().GetResult();

        public async Task<SendResponse> SendAsync(IFluentEmail email, CancellationToken? token = null)
        {
            var response = new SendResponse();
            var cancellationToken = token ?? CancellationToken.None;
            try
            {
                var message = CreateMessage(email);
                if (settings.UsePickupDirectory)
                {
                    Directory.CreateDirectory(settings.PickupDirectory);
                    await message.WriteToAsync(Path.Combine(settings.PickupDirectory, $"{Guid.NewGuid():N}.eml"), cancellationToken);
                }
                else
                {
                    using var client = new SmtpClient();
                    await client.ConnectAsync(settings.Server, settings.Port, settings.SocketOptions, cancellationToken);
                    if (settings.RequiresAuthentication)
                        await client.AuthenticateAsync(settings.User, settings.Password, cancellationToken);
                    await client.SendAsync(message, cancellationToken);
                    await client.DisconnectAsync(true, cancellationToken);
                }
                response.MessageId = message.MessageId;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "E-mail '{Subject}' could not be sent.", email.Data.Subject);
                response.ErrorMessages.Add(exception.Message);
            }
            return response;
        }

        public static MimeMessage CreateMessage(IFluentEmail email)
        {
            var data = email.Data;
            var message = new MimeMessage { Subject = data.Subject ?? string.Empty };
            message.From.Add(new MailboxAddress(data.FromAddress.Name ?? string.Empty, data.FromAddress.EmailAddress));
            message.To.AddRange(data.ToAddresses.Select(Mailbox));
            message.Cc.AddRange(data.CcAddresses.Select(Mailbox));
            message.Bcc.AddRange(data.BccAddresses.Select(Mailbox));
            message.ReplyTo.AddRange(data.ReplyToAddresses.Select(Mailbox));
            foreach (var header in data.Headers)
                message.Headers.Add(header.Key, header.Value);
            message.Priority = data.Priority switch
            {
                Priority.High => MessagePriority.Urgent,
                Priority.Low => MessagePriority.NonUrgent,
                _ => MessagePriority.Normal
            };

            var body = new BodyBuilder();
            if (data.IsHtml)
            {
                body.HtmlBody = data.Body;
                body.TextBody = data.PlaintextAlternativeBody;
            }
            else
            {
                body.TextBody = data.Body;
            }
            foreach (var attachment in data.Attachments)
            {
                var part = body.Attachments.Add(attachment.Filename, attachment.Data, ContentType.Parse(attachment.ContentType ?? "application/octet-stream"));
                if (attachment.IsInline)
                {
                    part.ContentId = attachment.ContentId;
                    part.ContentDisposition = new ContentDisposition(ContentDisposition.Inline);
                }
            }
            message.Body = body.ToMessageBody();
            return message;
        }

        private static MailboxAddress Mailbox(Address address) => new(address.Name ?? string.Empty, address.EmailAddress);
    }
}
