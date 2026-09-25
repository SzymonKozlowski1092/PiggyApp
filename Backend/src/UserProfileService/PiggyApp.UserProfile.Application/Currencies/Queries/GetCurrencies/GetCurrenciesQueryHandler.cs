using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.UserProfile.Application.Currencies.Dtos;
using PiggyApp.UserProfile.Domain.Repositories;

namespace PiggyApp.UserProfile.Application.Currencies.Queries.GetCurrencies
{
    internal sealed class GetCurrenciesQueryHandler(ICurrenciesRepository currenciesRepository)
        : IRequestHandler<GetCurrenciesQuery, ApplicationResult<IReadOnlyList<CurrencyCatalogResponseDto>>>
    {
        public async Task<ApplicationResult<IReadOnlyList<CurrencyCatalogResponseDto>>> Handle(
            GetCurrenciesQuery request,
            CancellationToken cancellationToken)
        {
            var codes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var code in request.Codes ?? [])
            {
                var codeResult = CurrencyCode.Create(code);
                if (codeResult.IsFailure)
                    return ApplicationResult<IReadOnlyList<CurrencyCatalogResponseDto>>.Failure(
                        codeResult.Error!.ToApplicationError());

                codes.Add(codeResult.Value!.Value);
            }

            var currencies = codes.Count == 0
                ? await currenciesRepository.GetAllAsync(cancellationToken)
                : await currenciesRepository.GetByCodesAsync(codes, cancellationToken);

            var missingCodes = codes.Except(currencies.Select(currency => currency.Code), StringComparer.Ordinal)
                .OrderBy(code => code, StringComparer.Ordinal)
                .ToArray();
            if (missingCodes.Length > 0)
                return ApplicationResult<IReadOnlyList<CurrencyCatalogResponseDto>>.Failure(
                    new NotFound($"Currencies not found: {string.Join(", ", missingCodes)}."));

            var result = currencies.OrderBy(currency => currency.Code, StringComparer.Ordinal)
                .Select(currency => new CurrencyCatalogResponseDto(
                    currency.Id, currency.Code, currency.Name, currency.Symbol, currency.Precision))
                .ToArray();

            return ApplicationResult<IReadOnlyList<CurrencyCatalogResponseDto>>.Success(result);
        }
    }
}
