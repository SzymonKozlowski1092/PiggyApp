namespace PiggyApp.Identity.Application.Abstractions.Email
{
    public interface IEmailSender
    {
        Task SendAsync(EmailMessage message, CancellationToken ct);
    }
}
