namespace PiggyApp.Application.Abstractions.Email
{
    public interface IEmailSender
    {
        Task SendAsync(EmailMessage message, CancellationToken ct);
    }
}
