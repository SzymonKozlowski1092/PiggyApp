using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Application.Abstractions.Authentication
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(User user);
    }
}
