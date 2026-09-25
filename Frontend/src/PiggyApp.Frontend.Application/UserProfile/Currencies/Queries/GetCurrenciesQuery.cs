using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.UserProfile.Currency.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Currencies.Queries;

public sealed record GetCurrenciesQuery : IRequest<Result<List<CurrencyCatalogResponseDto>>>;

