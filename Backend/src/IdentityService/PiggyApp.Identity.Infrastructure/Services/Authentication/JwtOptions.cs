namespace PiggyApp.Identity.Infrastructure.Services.Authentication
{
    internal class JwtOptions
    {
        public string Issuer { get; init; } = string.Empty;
        public string Audience { get; init; } = string.Empty;
        public string PrivateKeyPath { get; init; } = string.Empty;
        public string PublicKeyPath { get; init; } = string.Empty;
        public int AccessTokenExpirationMinutes { get; init; }
        public int RefreshTokenExpirationDays { get; init; }
    }
}
