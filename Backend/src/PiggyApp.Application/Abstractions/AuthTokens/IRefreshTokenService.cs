namespace PiggyApp.Application.Abstractions.AuthTokens
{
    public interface IRefreshTokenService
    {
        string GenerateRefreshToken();
        string ComputeHash(string refreshToken);
    }
}
