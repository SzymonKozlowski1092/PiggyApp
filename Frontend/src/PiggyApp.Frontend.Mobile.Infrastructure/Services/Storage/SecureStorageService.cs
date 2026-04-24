using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;

namespace PiggyApp.Frontend.Mobile.Infrastructure.Services.Storage
{
    internal class SecureStorageService : ISecureStorageService
    {
        private const string AccessTokenKey = "auth_access_token";
        private const string RefreshTokenKey = "auth_refresh_token";
        private const string AccessTokenExpiresAtKey = "auth_access_token_expires_at";
        private const string RefreshTokenExpiresAtKey = "auth_refresh_token_expires_at";
        private const string SessionIdKey = "auth_session_id";
        private const string DeviceIdKey = "auth_device_id";

        public async Task SaveAuthSessionAsync(AuthResponse authResponse)
        {
            await SecureStorage.Default.SetAsync(AccessTokenKey, authResponse.AccessToken);
            await SecureStorage.Default.SetAsync(RefreshTokenKey, authResponse.RefreshToken);
            await SecureStorage.Default.SetAsync(AccessTokenExpiresAtKey, authResponse.AccessTokenExpiresAt.ToString("O"));
            await SecureStorage.Default.SetAsync(RefreshTokenExpiresAtKey, authResponse.RefreshTokenExpiresAt.ToString("O"));
            await SecureStorage.Default.SetAsync(SessionIdKey, authResponse.SessionId.ToString());
        }

        public async Task<Guid> GetOrCreateDeviceId()
        {
            var existingId = await SecureStorage.Default.GetAsync(DeviceIdKey);

            if (!string.IsNullOrWhiteSpace(existingId))
                return Guid.Parse(existingId);

            var newId = Guid.NewGuid().ToString("N");
            await SecureStorage.Default.SetAsync(DeviceIdKey, newId);

            return Guid.Parse(newId);
        }

        /// <summary>
        /// Returns the device ID if it exists, otherwise returns null. This method does not create a new device ID.
        /// </summary>
        /// <returns>Guid: Device Id</returns>
        public async Task<Guid?> GetDeviceId()
        {
            var existingId = await SecureStorage.Default.GetAsync(DeviceIdKey);
            if (string.IsNullOrWhiteSpace(existingId))
                return null;

            return Guid.Parse(existingId);
        }

        public Task<string?> GetAccessTokenAsync()
        => SecureStorage.Default.GetAsync(AccessTokenKey);

        public Task<string?> GetRefreshTokenAsync()
            => SecureStorage.Default.GetAsync(RefreshTokenKey);

        public async Task<DateTimeOffset?> GetAccessTokenExpiresAtAsync()
        {
            var value = await SecureStorage.Default.GetAsync(AccessTokenExpiresAtKey);
            return DateTimeOffset.TryParse(value, out var result)
                ? result
                : null;
        }

        public async Task<DateTimeOffset?> GetRefreshTokenExpiresAtAsync()
        {
            var value = await SecureStorage.Default.GetAsync(RefreshTokenExpiresAtKey);
            return DateTimeOffset.TryParse(value, out var result)
                ? result
                : null;
        }

        public async Task<Guid?> GetSessionIdAsync()
        {
            var value = await SecureStorage.Default.GetAsync(SessionIdKey);

            return Guid.TryParse(value, out var result)
                ? result
                : null;
        }

        public Task ClearAuthSessionAsync()
        {
            SecureStorage.Default.Remove(AccessTokenKey);
            SecureStorage.Default.Remove(RefreshTokenKey);
            SecureStorage.Default.Remove(AccessTokenExpiresAtKey);
            SecureStorage.Default.Remove(RefreshTokenExpiresAtKey);
            SecureStorage.Default.Remove(SessionIdKey);

            return Task.CompletedTask;
        }
    }
}
