using Grpc.Core;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Integrations.Currencies.Abstractions.Models;
using PiggyApp.Backend.Integrations.Currencies.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Infrastructure.Grpc;
using UserProfile.Currencies.Grpc;

namespace PiggyApp.Backend.Integrations.Currencies.Infrastructure.Services
{
    internal sealed class CurrencyCatalogGrpcClient(
        CurrenciesGrpc.CurrenciesGrpcClient client,
        IUserContext userContext,
        ILogger<CurrencyCatalogGrpcClient> logger) : ICurrencyCatalog
    {
        public async Task<ApplicationResult<IReadOnlyList<CurrencyMetadata>>> GetByCodesAsync(
            IReadOnlyCollection<string> codes,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (codes.Count == 0)
                return ApplicationResult<IReadOnlyList<CurrencyMetadata>>.Success([]);

            var request = new GetCurrenciesRequest();
            request.Codes.AddRange(codes);

            var headers = new Metadata();
            if (!string.IsNullOrWhiteSpace(userContext.AccessToken))
                headers.Add("authorization", $"Bearer {userContext.AccessToken}");

            try
            {
                var response = await client.GetCurrenciesAsync(
                    request,
                    headers: headers,
                    deadline: DateTime.UtcNow.AddSeconds(10),
                    cancellationToken: cancellationToken);

                return ApplicationResult<IReadOnlyList<CurrencyMetadata>>.Success(
                    response.Currencies.Select(currency => new CurrencyMetadata(currency.Code, currency.Precision)).ToArray());
            }
            catch (RpcException) when (cancellationToken.IsCancellationRequested)
            {
                throw new OperationCanceledException(cancellationToken);
            }
            catch (RpcException exception)
            {
                logger.LogWarning(exception, "Could not read the currency catalog. gRPC status: {StatusCode}", exception.StatusCode);
                return exception.ToApplicationResult<IReadOnlyList<CurrencyMetadata>>();
            }
        }
    }
}
