namespace PiggyApp.Frontend.Contracts.Auth.Requests
{
    public sealed record ConfirmEmailRequest(
        string Email,
        string Code);
}
