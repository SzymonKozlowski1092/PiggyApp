using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Abstractions.Services.Currencies.Models;
using PiggyApp.Shared.Abstractions.Services.Currencies.Services;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.UserProfile.Application.Currencies.Queries.GetCurrencies;

namespace PiggyApp.UserProfile.Application.Currencies;

internal sealed class ModuleCurrencyCatalog(
    ISender sender, IUserContext userContext, ILogger<ModuleCurrencyCatalog> logger) : ICurrencyCatalog
{
    public async Task<ApplicationResult<IReadOnlyList<CurrencyMetadata>>> GetByCodesAsync(
        IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (codes.Count == 0)
            return ApplicationResult<IReadOnlyList<CurrencyMetadata>>.Success([]);
        if (!userContext.IsAuthenticated)
            return ApplicationResult<IReadOnlyList<CurrencyMetadata>>.Failure(
                new Unauthorized("Authentication is required."));

        try
        {
            var result = await sender.Send(new GetCurrenciesQuery(codes.ToArray()), cancellationToken);
            if (result.IsFailure)
            {
                // Preserve the Expenses error response for invalid codes returned by the catalog.
                var error = result.Error! is UnprocessableEntity invalidCode
                    ? new InternalServerError(invalidCode.Message)
                    : result.Error!;
                return ApplicationResult<IReadOnlyList<CurrencyMetadata>>.Failure(error);
            }

            return ApplicationResult<IReadOnlyList<CurrencyMetadata>>.Success(
                result.Data!.Select(currency => new CurrencyMetadata(currency.Code, currency.Precision)).ToArray());
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not read the currency catalog.");
            return ApplicationResult<IReadOnlyList<CurrencyMetadata>>.Failure(new InternalServerError("Something went wrong"));
        }
    }
}
