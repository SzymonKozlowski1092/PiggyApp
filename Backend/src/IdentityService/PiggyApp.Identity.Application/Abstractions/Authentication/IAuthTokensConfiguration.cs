namespace PiggyApp.Identity.Application.Abstractions.Authentication
{
    public interface IAuthTokensConfiguration
    {
        int AccessTokenExpirationMinutes { get; }
        int RefreshTokenExpirationDays { get; }
    }
}
