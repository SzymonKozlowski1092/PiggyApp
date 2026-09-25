using PiggyApp.Backend.Integrations.Currencies.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Application.Expenses.Factories
{
    internal sealed class ExpenseFactory(
        ICurrencyCatalog catalog,
        ICurrenciesFxRateService currenciesFxRateService) : IExpenseFactory
    {
        public async Task<ApplicationResult<Expense>> CreateAsync(
            string name,
            string originalCurrencyCode,
            string threadCurrencyCode,
            DateTimeOffset expenseDate,
            Guid createdByThreadMemberId,
            Guid threadId,
            DateTimeOffset? createdAt = null,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var originalCodeResult = CurrencyCode.Create(originalCurrencyCode);
            if (originalCodeResult.IsFailure)
                return originalCodeResult.ToFailureApplicationResult<Expense>();

            var threadCodeResult = CurrencyCode.Create(threadCurrencyCode);
            if (threadCodeResult.IsFailure)
                return threadCodeResult.ToFailureApplicationResult<Expense>();

            var originalCode = originalCodeResult.Value!.Value;
            var threadCode = threadCodeResult.Value!.Value;

            var codes = new[] { originalCode, threadCode }.Distinct(StringComparer.Ordinal).ToArray();

            var catalogResult = await catalog.GetByCodesAsync(codes, cancellationToken);
            if (catalogResult.IsFailure)
                return ApplicationResult<Expense>.Failure(catalogResult.Error!);

            if (catalogResult.Data is null || catalogResult.Data.Count != codes.Length)
                return InvalidCatalogResponse();

            var currenciesSnapshots = new Dictionary<string, CurrencySnapshot>(StringComparer.Ordinal);
            foreach (var currency in catalogResult.Data)
            {
                if (currency is null)
                    return InvalidCatalogResponse();

                var snapshotResult = CurrencySnapshot.Create(currency.Code, currency.Precision);
                if (snapshotResult.IsFailure)
                    return InvalidCatalogResponse();

                var snapshot = snapshotResult.Value!;
                if (!codes.Contains(snapshot.Code.Value, StringComparer.Ordinal) ||
                    !currenciesSnapshots.TryAdd(snapshot.Code.Value, snapshot))
                    return InvalidCatalogResponse();
            }

            var fxRateResult = await currenciesFxRateService.GetCurrencyFxRateAsync(
                currenciesSnapshots[originalCode].Code.Value,
                currenciesSnapshots[threadCode].Code.Value,
                cancellationToken);
            if (fxRateResult.IsFailure)
                return ApplicationResult<Expense>.Failure(fxRateResult.Error!);

            var expenseResult = Expense.Create(
                name,
                currenciesSnapshots[originalCode],
                currenciesSnapshots[threadCode],
                fxRateResult.Data!.FxRate,
                expenseDate,
                createdByThreadMemberId,
                threadId,
                createdAt);

            return expenseResult.IsFailure
                ? expenseResult.ToFailureApplicationResult()
                : ApplicationResult<Expense>.Success(expenseResult.Value!);
        }

        private static ApplicationResult<Expense> InvalidCatalogResponse() =>
            ApplicationResult<Expense>.Failure(
                new InternalServerError("The currency catalog returned invalid or incomplete currency metadata."));
    }
}
