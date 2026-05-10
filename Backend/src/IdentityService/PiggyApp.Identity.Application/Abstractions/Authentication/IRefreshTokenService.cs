namespace PiggyApp.Identity.Application.Abstractions.Authentication
{
    public interface IRefreshTokenService
    {
        string GenerateRefreshToken();
        string ComputeHash(string refreshToken);
    }
}
