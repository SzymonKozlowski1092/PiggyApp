using PiggyApp.Frontend.Application.Auth.Dtos.Responses;

namespace PiggyApp.Frontend.Application.Abstractions.Storage
{
    public interface ISecureStorageService
    {
        Task SaveAuthSessionAsync(AuthResponse authResponse);
        Task<Guid> GetOrCreateDeviceId();
        Task<Guid?> GetDeviceId(); 
        Task<string?> GetAccessTokenAsync();
        Task<string?> GetRefreshTokenAsync();
        Task<DateTimeOffset?> GetAccessTokenExpiresAtAsync();
        Task<DateTimeOffset?> GetRefreshTokenExpiresAtAsync();
        Task<Guid?> GetSessionIdAsync();
        Task ClearAuthSessionAsync();
        Task<Guid?> GetUserIdAsync();
    }
}
