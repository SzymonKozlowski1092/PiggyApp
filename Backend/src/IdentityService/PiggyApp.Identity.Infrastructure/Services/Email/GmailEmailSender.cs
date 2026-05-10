using Microsoft.Extensions.Options;
using PiggyApp.Identity.Application.Abstractions.Email;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;

namespace PiggyApp.Identity.Infrastructure.Services.Email
{
    internal sealed class GmailEmailSender : IEmailSender
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<GmailEmailSender> _logger;
        public GmailEmailSender(IOptions<EmailSettings> emailSettings, ILogger<GmailEmailSender> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public async Task SendAsync(EmailMessage message, CancellationToken ct)
        {
            _logger.LogInformation("Sending email to {Email}", message.To);

            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.From));
            mimeMessage.To.Add(MailboxAddress.Parse(message.To));
            mimeMessage.Subject = message.Subject;

            mimeMessage.Body = new BodyBuilder
            {
                HtmlBody = message.HtmlBody,
                TextBody = message.TextBody
            }.ToMessageBody();

            using var client = new SmtpClient();

            var socketOptions = _emailSettings.UseSsl
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

            await client.ConnectAsync(_emailSettings.Host, _emailSettings.Port, socketOptions, ct);
            await client.AuthenticateAsync(_emailSettings.UserName, _emailSettings.Password, ct);
            await client.SendAsync(mimeMessage, ct);
            await client.DisconnectAsync(true, ct);

            _logger.LogInformation("Email sent to {Email}", message.To);
        }
    }
}
