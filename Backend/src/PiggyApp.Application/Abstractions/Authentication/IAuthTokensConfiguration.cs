namespace PiggyApp.Application.Abstractions.Authentication
{
    public interface IAuthTokensConfiguration
    {
        int AccessTokenExpirationMinutes { get; }
        int RefreshTokenExpirationDays { get; }
    }
}
