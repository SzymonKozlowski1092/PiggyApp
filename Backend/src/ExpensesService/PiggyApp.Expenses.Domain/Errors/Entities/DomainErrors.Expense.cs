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

            public static DomainError SameCurrencyRequiresUnitFxRate() =>
                new("Expense.SameCurrencyRequiresUnitFxRate",
                    "The FX rate must be 1 when both currencies are the same.",
                    DomainErrorType.Validation);

            public static DomainError InvalidEditedAt() =>
                new("Expense.InvalidEditedAt",
                    "The edit date cannot precede the expense creation date.",
                    DomainErrorType.Validation);

            public static DomainError InvalidDeletedAt() =>
                new("Expense.InvalidDeletedAt",
                    "The deletion date cannot precede the expense creation date.",
                    DomainErrorType.Validation);

            public static DomainError AmountsOutOfRange() =>
                new("Expense.AmountsOutOfRange",
                    "The expense amounts exceed the supported range.",
                    DomainErrorType.Validation);

            public static DomainError ItemRequired() =>
                new("Expense.ItemRequired", "An expense item cannot be null.", DomainErrorType.Validation);

            public static DomainError PayerRequired() =>
                new("Expense.PayerRequired", "An expense payer cannot be null.", DomainErrorType.Validation);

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

            public static DomainError DuplicatedPayer() =>
                new("Expense.DuplicatedPayer",
                    "The expense cannot have duplicated payers.");

            public static DomainError PayersTotalNotEqualToExpenseTotal() =>
                new("Expense.PayersTotalNotEqualToExpenseTotal",
                    "The total amount paid by the payers does not equal the expense total.");

            public static DomainError Deleted() =>
                new("Expense.Deleted",
                    "The expense has been deleted and cannot be modified.");
        }
    }
}
