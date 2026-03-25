using PiggyApp.Domain.Entities;

namespace PiggyApp.Application.Abstractions.Authentication
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(User user);
    }
}
