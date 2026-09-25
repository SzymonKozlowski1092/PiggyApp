using MediatR;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Currency;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Currency.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Currencies.Queries;

internal sealed class GetCurrenciesQueryHandler(ICurrenciesApiClient client)
    : IRequestHandler<GetCurrenciesQuery, Result<List<CurrencyCatalogResponseDto>>>
{
    public async Task<Result<List<CurrencyCatalogResponseDto>>> Handle(GetCurrenciesQuery request, CancellationToken ct)
    {
        var response = await client.GetAllAsync(ct);
        return response.IsSuccess
            ? Result<List<CurrencyCatalogResponseDto>>.Success(response.Data!)
            : Result<List<CurrencyCatalogResponseDto>>.Failure(response.ToAppError("Nie udało się pobrać walut."));
    }
}

