using PiggyApp.Frontend.Application.Abstractions.Storage;
using System.Net.Http.Headers;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using System.Net;

namespace PiggyApp.Frontend.Infrastructure.Api.Common
{
    internal sealed class BearerTokenHandler(ISecureStorageService secureStorage,
        ISessionRefreshService sessionRefresh) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
        {
            if (IsPublicAuthEndpoint(request.RequestUri))
                return await base.SendAsync(request, cancellationToken);

            var session = await secureStorage.GetAuthSessionSnapshotAsync();
            request.Headers.Authorization = string.IsNullOrWhiteSpace(session.AccessToken)
                ? null : new AuthenticationHeaderValue("Bearer", session.AccessToken);

            using var retry = await CloneAsync(request, cancellationToken);
            var response = await base.SendAsync(request, cancellationToken);
            if (response.StatusCode != HttpStatusCode.Unauthorized) return response;
            try
            {
                var token = await sessionRefresh.RefreshAsync(session, cancellationToken);
                if (string.IsNullOrWhiteSpace(token)) return response;
                cancellationToken.ThrowIfCancellationRequested();
                retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                response.Dispose();
                // Call the inner handler directly: a second 401 is returned as-is.
                return await base.SendAsync(retry, cancellationToken);
            }
            catch
            {
                response.Dispose();
                throw;
            }
        }

        private static bool IsPublicAuthEndpoint(Uri? uri)
            => uri?.AbsolutePath.TrimEnd('/').ToLowerInvariant() is
                "/api/auth/login" or "/api/auth/register" or "/api/auth/refresh-session" or
                "/api/auth/email-verification/send" or "/api/auth/email-verification/confirm" or
                "/api/auth/reset-password/send" or "/api/auth/reset-password/confirm";

        private static async Task<HttpRequestMessage> CloneAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var clone = new HttpRequestMessage(request.Method, request.RequestUri)
            {
                Version = request.Version,
                VersionPolicy = request.VersionPolicy
            };
            try
            {
                foreach (var header in request.Headers)
                    clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
                foreach (var option in request.Options)
                    clone.Options.Set(new HttpRequestOptionsKey<object?>(option.Key), option.Value);
                if (request.Content is not null)
                {
                    clone.Content = new ByteArrayContent(await request.Content.ReadAsByteArrayAsync(ct));
                    foreach (var header in request.Content.Headers)
                        clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
                return clone;
            }
            catch
            {
                clone.Dispose();
                throw;
            }
        }
    }
}
