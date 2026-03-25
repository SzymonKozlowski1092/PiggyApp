using Microsoft.Extensions.Options;
using PiggyApp.Application.Abstractions.AuthTokens;

namespace PiggyApp.Infrastructure.Services.AuthTokens
{
    internal class AuthTokensConfiguration(IOptions<JwtOptions> options) : IAuthTokensConfiguration
    {
        public int AccessTokenExpirationMinutes => options.Value.AccessTokenExpirationMinutes;
        public int RefreshTokenExpirationDays => options.Value.RefreshTokenExpirationDays;
    }
}
