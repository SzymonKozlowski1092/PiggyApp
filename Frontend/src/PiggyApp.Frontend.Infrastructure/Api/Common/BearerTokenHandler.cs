using PiggyApp.Frontend.Application.Abstractions.Storage;
using System.Net.Http.Headers;

namespace PiggyApp.Frontend.Infrastructure.Api.Common
{
    internal sealed class BearerTokenHandler(ISecureStorageService secureStorage) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
        {
            var token = await secureStorage.GetAccessTokenAsync();

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
