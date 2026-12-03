using System.Security.Claims;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;

namespace PiggyApp.Backend;

internal sealed class HttpUserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public Guid? UserId =>
        Guid.TryParse(User?.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId)
            ? userId
            : null;

    public string Email => User?.FindFirst(ClaimTypes.Email)?.Value!;
}
