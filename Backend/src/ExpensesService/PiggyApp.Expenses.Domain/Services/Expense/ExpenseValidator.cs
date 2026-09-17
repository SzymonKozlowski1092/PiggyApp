using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.ValueObjects.Expense;

namespace PiggyApp.Expenses.Domain.Services.Expense
{
    internal static class ExpenseValidator
    {
        internal static DomainResult ValidateCreationData(
            string name,
            out ExpenseName? validatedName,
            CurrencySnapshot originalCurrency,
            CurrencySnapshot threadCurrency,
            decimal fxRateOriginalToThread,
            DateTimeOffset expenseDate,
            Guid createdByThreadMemberId,
            Guid threadId,
            DateTimeOffset now)
        {
            validatedName = null;

            var createNameResult = ExpenseName.Create(name);
            if (createNameResult.IsFailure)
                return DomainResult.Failure(createNameResult.Error!);
            validatedName = createNameResult.Value!;

            if (originalCurrency is null)
                return DomainResult.Failure(DomainErrors.Expense.OriginalCurrencyRequired());

            if (threadCurrency is null)
                return DomainResult.Failure(DomainErrors.Expense.ThreadCurrencyRequired());

            if (originalCurrency.Code == threadCurrency.Code && originalCurrency.Precision != threadCurrency.Precision)
                return DomainResult.Failure(DomainErrors.Expense.InconsistentCurrencyPrecision());

            if (fxRateOriginalToThread <= 0)
                return DomainResult.Failure(DomainErrors.Expense.InvalidFxRate());

            if (originalCurrency.Code == threadCurrency.Code && fxRateOriginalToThread != 1m)
                return DomainResult.Failure(DomainErrors.Expense.SameCurrencyRequiresUnitFxRate());

            if (expenseDate == default || expenseDate > now)
                return DomainResult.Failure(DomainErrors.Expense.InvalidExpenseDate());

            if (createdByThreadMemberId == default)
                return DomainResult.Failure(DomainErrors.Expense.CreatedByThreadMemberIdRequired());

            if (threadId == default)
                return DomainResult.Failure(DomainErrors.Expense.ThreadIdRequired());

            return DomainResult.Success();
        }
    }
}
