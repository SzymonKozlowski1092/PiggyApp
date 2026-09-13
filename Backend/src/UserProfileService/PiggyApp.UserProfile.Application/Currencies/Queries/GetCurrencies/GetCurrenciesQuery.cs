using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.UserProfile.Application.Currencies.Dtos;

namespace PiggyApp.UserProfile.Application.Currencies.Queries.GetCurrencies
{
    public sealed record GetCurrenciesQuery(IReadOnlyCollection<string>? Codes = null)
        : IRequest<ApplicationResult<IReadOnlyList<CurrencyCatalogResponseDto>>>;
}
