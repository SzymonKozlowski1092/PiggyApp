using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.Payers;

namespace PiggyApp.Expenses.Domain.Services.ExpensePayers
{
    internal static class ExpensePayersFactory
    {
        internal static DomainResult<IReadOnlyList<ExpensePayer>> PreparePayers(
            IEnumerable<CreatePayer> payers,
            CreatePayerContext context)
        {
            var inputs = payers.ToArray();
            var memberIds = new HashSet<Guid>();
            foreach (var payer in inputs)
            {
                if (payer is null)
                    return DomainResult<IReadOnlyList<ExpensePayer>>.Failure(DomainErrors.Expense.PayerRequired());

                var validationResult = payer.Validate(context.OriginalCurrencyPrecision);
                if (validationResult.IsFailure)
                    return DomainResult<IReadOnlyList<ExpensePayer>>.Failure(validationResult.Error!);

                if (!memberIds.Add(payer.ThreadMemberId))
                    return DomainResult<IReadOnlyList<ExpensePayer>>.Failure(DomainErrors.Expense.DuplicatedPayer());
            }

            var allocationResult = PayerAmountAllocator.Allocate(
                inputs, context.TotalOriginalCurrency.Value, context.TotalThreadCurrency.Value, context.ThreadCurrencyPrecision);
            if (allocationResult.IsFailure)
                return DomainResult<IReadOnlyList<ExpensePayer>>.Failure(allocationResult.Error!);

            var candidates = new List<ExpensePayer>(inputs.Length);
            for (var index = 0; index < inputs.Length; index++)
            {
                var payerResult = ExpensePayer.Create(
                    context.ExpenseId, inputs[index], allocationResult.Value![index],
                    context.OriginalCurrencyPrecision, context.ThreadCurrencyPrecision);
                if (payerResult.IsFailure)
                    return DomainResult<IReadOnlyList<ExpensePayer>>.Failure(payerResult.Error!);

                candidates.Add(payerResult.Value!);
            }

            return DomainResult<IReadOnlyList<ExpensePayer>>.Success(candidates);
        }
    }
}
