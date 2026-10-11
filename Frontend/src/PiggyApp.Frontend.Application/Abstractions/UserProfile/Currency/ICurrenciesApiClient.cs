using PiggyApp.Frontend.Contracts.Common.ApiResult;
using PiggyApp.Frontend.Contracts.UserProfile.Currency.Responses;

namespace PiggyApp.Frontend.Application.Abstractions.UserProfile.Currency;

public interface ICurrenciesApiClient
{
    Task<ApiResult<List<CurrencyCatalogResponseDto>>> GetAllAsync(CancellationToken ct = default);
}

