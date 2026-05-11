using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PiggyApp.Identity.Application.Abstractions.Authentication;
using PiggyApp.Identity.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PiggyApp.Identity.Infrastructure.Services.Authentication
{
    internal class JwtTokenService(IOptions<JwtOptions> jwtOptions) : IJwtTokenService
    {
        public string GenerateAccessToken(User user)
        {
            var key = File.ReadAllText(jwtOptions.Value.PrivateKeyPath);
            using var rsa = RSA.Create();
            rsa.ImportFromPem(key.ToCharArray());

            var signingKey = new RsaSecurityKey(rsa);
             
            var credentials = new SigningCredentials(
                signingKey,
                SecurityAlgorithms.RsaSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("AccountStatus", user.Status.ToString())
            };

            var expires = DateTime.UtcNow.AddMinutes(jwtOptions.Value.AccessTokenExpirationMinutes);

            var token = new JwtSecurityToken(
                issuer: jwtOptions.Value.Issuer,
                audience: jwtOptions.Value.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
