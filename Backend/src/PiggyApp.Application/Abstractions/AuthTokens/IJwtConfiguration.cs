namespace PiggyApp.Application.Abstractions.AuthTokens
{
    public interface IJwtConfiguration
    {
        int AccessTokenExpirationMinutes { get; }
        int RefreshTokenExpirationDays { get; }
    }
}
