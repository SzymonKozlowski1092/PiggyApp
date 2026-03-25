namespace PiggyApp.Application.Abstractions.Authentication
{
    public interface IRefreshTokenService
    {
        string GenerateRefreshToken();
        string ComputeHash(string refreshToken);
    }
}
