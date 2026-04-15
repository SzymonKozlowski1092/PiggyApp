namespace PiggyApp.Application.Auth.Dtos.Responses
{
    public sealed record AuthResponse(
        string AccessToken,
        string RefreshToken,
        DateTimeOffset AccessTokenExpiresAt,
        DateTimeOffset RefreshTokenExpiresAt,
        Guid SessionId);
}
