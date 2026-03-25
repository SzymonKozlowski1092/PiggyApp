namespace PiggyApp.Application.Abstractions.AuthTokens
{
    public interface IAuthTokensConfiguration
    {
        int AccessTokenExpirationMinutes { get; }
        int RefreshTokenExpirationDays { get; }
    }
}
