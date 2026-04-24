using PiggyApp.Frontend.Core.Constants;

namespace PiggyApp.Frontend.Contracts.Auth.Requests
{
    public sealed record LoginRequest(
        string Email, 
        string Password,
        Guid DeviceId,
        string? IpAddress = null,
        string? UserAgent = null,
        ClientType? ClientType = null);
}