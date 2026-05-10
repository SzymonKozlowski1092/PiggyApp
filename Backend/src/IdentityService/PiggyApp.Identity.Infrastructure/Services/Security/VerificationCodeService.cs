using Microsoft.Extensions.Options;
using PiggyApp.Identity.Application.Abstractions.Security;
using System.Security.Cryptography;
using System.Text;

namespace PiggyApp.Identity.Infrastructure.Services.Security
{
    internal class VerificationCodeService(IOptions<VerificationCodeOptions> options) : IVerificationCodeService
    {
        public string Generate(int digits)
        {
            if (digits < 6 || digits > 12)
                throw new Exception("Digits must be between 6 and 12.");

            var min = (int)Math.Pow(10, digits - 1);
            var max = (int)Math.Pow(10, digits);

            return RandomNumberGenerator.GetInt32(min, max).ToString();
        }

        public string HashCode(Guid userId, string code) =>
            Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes($"{userId}:{code}:{options.Value.Salt}")));

        public bool VerifyCode(Guid userId, string code, string codeHash) =>
            CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(HashCode(userId, code)),
                Convert.FromBase64String(codeHash));
    }
}
