using Microsoft.Extensions.Options;
using PiggyApp.Identity.Application.Abstractions.Authentication;

namespace PiggyApp.Identity.Infrastructure.Services.Authentication
{
    internal class AuthTokensConfiguration(IOptions<JwtOptions> options) : IAuthTokensConfiguration
    {
        public int AccessTokenExpirationMinutes => options.Value.AccessTokenExpirationMinutes;
        public int RefreshTokenExpirationDays => options.Value.RefreshTokenExpirationDays;
    }
}
