namespace PiggyApp.Frontend.Contracts.Auth.Requests
{
    public sealed record SendEmailVerificationCodeRequest(
        string Email);
}
