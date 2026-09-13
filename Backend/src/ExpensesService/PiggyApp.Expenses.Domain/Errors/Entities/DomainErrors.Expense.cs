using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class Expense 
        {
            public static DomainError OriginalCurrencyRequired() =>
                new("Expense.OriginalCurrencyRequired",
                    "The original currency snapshot is required.",
                    DomainErrorType.Validation);

            public static DomainError ThreadCurrencyRequired() =>
                new("Expense.ThreadCurrencyRequired",
                    "The thread currency snapshot is required.",
                    DomainErrorType.Validation);

            public static DomainError InconsistentCurrencyPrecision() =>
                new("Expense.InconsistentCurrencyPrecision",
                    "The same currency must have the same precision in both expense snapshots.",
                    DomainErrorType.Validation);

            public static DomainError InvalidFxRate() =>
                new("Expense.InvalidFxRate",
                    "The FX rate must be greater than 0.");

            public static DomainError InvalidExpenseDate() =>
                new("Expense.InvalidExpenseDate",
                    "The expense date must be a valid date in the past.",
                    DomainErrorType.Validation);

            public static DomainError CreatedByThreadMemberIdRequired() =>
                new("Expense.CreatedByThreadMemberIdRequired",
                    "The CreatedByThreadMemberId is required.");

            public static DomainError ThreadIdRequired() =>
                new("Expense.ThreadIdRequired",
                    "The ThreadId is required.");

            public static DomainError PayerAlreadyMember(Guid threadMemberId) =>
                new("Expense.PayerAlreadyMember",
                    $"The payer with ThreadMemberId '{threadMemberId}' is already a member of this expense.");

            public static DomainError PayerNotExists(Guid threadMemberId) =>
                new("Expense.PayerNotExists",
                    $"The payer with ThreadMemberId '{threadMemberId}' does not exist.");

            public static DomainError ItemNotExists(Guid itemId) =>
                new("Expense.ItemNotExists",
                    $"The expense item with Id '{itemId}' does not exist.");

            public static DomainError AlreadyDeleted() =>
                new("Expense.AlreadyDeleted",
                    "The expense has already been deleted.");
        }
    }
}
