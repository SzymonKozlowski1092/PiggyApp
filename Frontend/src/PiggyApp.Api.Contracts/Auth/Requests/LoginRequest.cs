using PiggyApp.Core.Constants;

namespace PiggyApp.Api.Contracts.Auth.Requests
{
    public sealed record LoginRequest(
        string Email, 
        string Password,
        Guid DeviceId,
        string? IpAddress = null,
        string? UserAgent = null,
        ClientType? ClientType = null);
}