using Microsoft.AspNetCore.Http;
using PiggyApp.Identity.Application.Abstractions.Authentication;
using System.Security.Claims;

namespace PiggyApp.Identity.Infrastructure.Services.Authentication
{
    internal class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
    {
        public bool IsAuthenticated =>
        httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public Guid? UserId
        {
            get
            {
                var claimValue = httpContextAccessor.HttpContext?
                    .User?
                    .FindFirst(ClaimTypes.NameIdentifier)?
                    .Value;

                return Guid.TryParse(claimValue, out var userId)
                    ? userId
                    : null;
            }
        }

        public string Email =>
            httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value!;
    }
}
