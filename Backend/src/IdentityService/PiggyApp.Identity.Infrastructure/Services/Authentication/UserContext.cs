using Microsoft.AspNetCore.Http;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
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

        public string? AccessToken
        {
            get
            {
                var authorizationHeader = httpContextAccessor.HttpContext?
                    .Request
                    .Headers
                    .Authorization
                    .ToString();
                if (string.IsNullOrWhiteSpace(authorizationHeader))
                    return null;

                if (!authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                    return null;

                return authorizationHeader["Bearer ".Length..];
            }
        }
    }
}
