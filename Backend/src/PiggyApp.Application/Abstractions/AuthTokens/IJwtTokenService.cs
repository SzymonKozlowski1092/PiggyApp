using PiggyApp.Domain.Entities;

namespace PiggyApp.Application.Abstractions.AuthTokens
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(User user);
    }
}
