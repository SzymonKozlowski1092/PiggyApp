using PiggyApp.Identity.Application.Abstractions.Authentication;
using System.Security.Cryptography;
using System.Text;

namespace PiggyApp.Identity.Infrastructure.Services.Authentication
{
    internal class RefreshTokenService : IRefreshTokenService
    {
        public string ComputeHash(string refreshToken)
        {
            var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));
            return Convert.ToHexString(hashBytes);
        }

        public string GenerateRefreshToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(bytes);
        }
    }
}
