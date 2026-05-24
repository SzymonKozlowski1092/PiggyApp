using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using PiggyApp.Identity.Application.Abstractions.Email;

namespace PiggyApp.Identity.Infrastructure.Services.Email;

internal class MailpitEmailSender(
    ILogger<MailpitEmailSender> logger,
    IConfiguration configuration) : IEmailSender
{
    public async Task SendAsync(EmailMessage message, CancellationToken ct)
    {
        logger.LogInformation("Sending email to {Email}", message.To);

        var mimeMessage = new MimeMessage();
        mimeMessage.From.Add(new MailboxAddress("PiggyApp", "no-reply@piggyapp.com"));
        mimeMessage.To.Add(MailboxAddress.Parse(message.To));
        mimeMessage.Subject = message.Subject;

        mimeMessage.Body = new BodyBuilder
        {
            HtmlBody = message.HtmlBody,
            TextBody = message.TextBody
        }.ToMessageBody();

        var host = configuration["Mailpit:Smtp:Host"] ?? "localhost";
        var port = configuration.GetValue<int?>("Mailpit:Smtp:Port") ?? 1025;

        using var client = new SmtpClient();

        await client.ConnectAsync(host, port, MailKit.Security.SecureSocketOptions.None, ct);
        await client.SendAsync(mimeMessage, ct);
        await client.DisconnectAsync(true, ct);

        logger.LogInformation("Email sent to {Email}", message.To);
    }
}