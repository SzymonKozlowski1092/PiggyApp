using System.Text;
using System.Text.Json;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;

namespace PiggyApp.Mobile.Common.Services.Storage
{
    internal class SecureStorageService : ISecureStorageService
    {
        private const string AccessTokenKey = "auth_access_token";
        private const string RefreshTokenKey = "auth_refresh_token";
        private const string AccessTokenExpiresAtKey = "auth_access_token_expires_at";
        private const string RefreshTokenExpiresAtKey = "auth_refresh_token_expires_at";
        private const string SessionIdKey = "auth_session_id";
        private const string DeviceIdKey = "auth_device_id";
        private const string UserIdKey = "auth_user_id";
        private const string UserIdClaimKey = "sub";
        private static readonly SemaphoreSlim AuthSessionGate = new(1, 1);

        public async Task SaveAuthSessionAsync(AuthResponse authResponse)
        {
            await AuthSessionGate.WaitAsync();
            try { await SaveAuthSessionCoreAsync(authResponse); }
            finally { AuthSessionGate.Release(); }
        }

        public async Task<AuthSessionSnapshot> GetAuthSessionSnapshotAsync()
        {
            await AuthSessionGate.WaitAsync();
            try { return await GetAuthSessionSnapshotCoreAsync(); }
            finally { AuthSessionGate.Release(); }
        }

        public async Task<bool> TrySaveRefreshedSessionAsync(AuthSessionSnapshot expected, AuthResponse refreshed)
        {
            await AuthSessionGate.WaitAsync();
            try
            {
                // Login, logout and refresh share this gate. A delayed refresh
                // cannot overwrite a session that was replaced or cleared.
                if (await GetAuthSessionSnapshotCoreAsync() != expected) return false;
                await SaveAuthSessionCoreAsync(refreshed);
                return true;
            }
            finally { AuthSessionGate.Release(); }
        }

        private async Task<AuthSessionSnapshot> GetAuthSessionSnapshotCoreAsync()
            => new(await GetAccessTokenAsync(), await GetRefreshTokenAsync(),
                await GetSessionIdAsync(), await GetUserIdAsync());

        private static async Task SaveAuthSessionCoreAsync(AuthResponse authResponse)
        {
            await SecureStorage.Default.SetAsync(AccessTokenKey, authResponse.AccessToken);
            await SecureStorage.Default.SetAsync(RefreshTokenKey, authResponse.RefreshToken);
            await SecureStorage.Default.SetAsync(AccessTokenExpiresAtKey, authResponse.AccessTokenExpiresAt.ToString("O"));
            await SecureStorage.Default.SetAsync(RefreshTokenExpiresAtKey, authResponse.RefreshTokenExpiresAt.ToString("O"));
            await SecureStorage.Default.SetAsync(SessionIdKey, authResponse.SessionId.ToString());

            var userId = TryGetUserIdFromAccessToken(authResponse.AccessToken);
            if (userId.HasValue)
                await SecureStorage.Default.SetAsync(UserIdKey, userId.Value.ToString());
            else
                SecureStorage.Default.Remove(UserIdKey);
        }

        public async Task<Guid> GetOrCreateDeviceId()
        {
            var existingId = await SecureStorage.Default.GetAsync(DeviceIdKey);

            if (Guid.TryParse(existingId, out var deviceId))
                return deviceId;

            SecureStorage.Default.Remove(DeviceIdKey);

            var newId = Guid.NewGuid();
            await SecureStorage.Default.SetAsync(DeviceIdKey, newId.ToString("N"));

            return newId;
        }

        /// <summary>
        /// Returns the device ID if it exists, otherwise returns null. This method does not create a new device ID.
        /// </summary>
        /// <returns>Guid: Device Id</returns>
        public async Task<Guid?> GetDeviceId()
        {
            var existingId = await SecureStorage.Default.GetAsync(DeviceIdKey);

            return Guid.TryParse(existingId, out var deviceId)
                ? deviceId
                : null;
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

        public async Task<Guid?> GetUserIdAsync()
        {
            var value = await SecureStorage.Default.GetAsync(UserIdKey);

            return Guid.TryParse(value, out var result)
                ? result
                : null;
        }

        public async Task ClearAuthSessionAsync()
        {
            await AuthSessionGate.WaitAsync();
            try { ClearAuthSessionCore(); }
            finally { AuthSessionGate.Release(); }
        }

        private static void ClearAuthSessionCore()
        {
            SecureStorage.Default.Remove(AccessTokenKey);
            SecureStorage.Default.Remove(RefreshTokenKey);
            SecureStorage.Default.Remove(AccessTokenExpiresAtKey);
            SecureStorage.Default.Remove(RefreshTokenExpiresAtKey);
            SecureStorage.Default.Remove(SessionIdKey);
            SecureStorage.Default.Remove(UserIdKey);
        }

        private static Guid? TryGetUserIdFromAccessToken(string? accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
                return null;

            var parts = accessToken.Split('.');
            if (parts.Length < 2)
                return null;

            try
            {
                var payloadJson = DecodeBase64Url(parts[1]);

                using var document = JsonDocument.Parse(payloadJson);
                var root = document.RootElement;

                if (!root.TryGetProperty(UserIdClaimKey, out var userIdClaim))
                    return null;

                var userIdValue = userIdClaim.GetString();

                return Guid.TryParse(userIdValue, out var userId)
                    ? userId
                    : null;
            }
            catch
            {
                return null;
            }
        }

        private static string DecodeBase64Url(string value)
        {
            var padded = value
                .Replace('-', '+')
                .Replace('_', '/');

            switch (padded.Length % 4)
            {
                case 2:
                    padded += "==";
                    break;
                case 3:
                    padded += "=";
                    break;
            }

            var bytes = Convert.FromBase64String(padded);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
