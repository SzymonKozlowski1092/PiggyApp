using PiggyApp.Frontend.Application.Abstractions.UserProfile.Currency;
using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.UserProfile.Currency.Responses;
using PiggyApp.Frontend.Infrastructure.Api.Common;

namespace PiggyApp.Frontend.Infrastructure.Api.UserProfile.Currency;

internal sealed class CurrenciesApiClient(HttpClient httpClient) : BaseApiClient(httpClient), ICurrenciesApiClient
{
    public Task<ApiResult<List<CurrencyCatalogResponseDto>>> GetAllAsync(CancellationToken ct = default)
        => SendAsync<List<CurrencyCatalogResponseDto>>(HttpMethod.Get, "currencies", queryParams: null, ct: ct);
}

