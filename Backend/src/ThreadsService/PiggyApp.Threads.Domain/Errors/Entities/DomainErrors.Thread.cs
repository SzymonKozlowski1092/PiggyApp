using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class Thread
        {
            public static DomainError CurrencyCodeValidationError(DomainError currencyCodeError) =>
                new DomainError(
                    $"Thread.{currencyCodeError.Code}",
                    $"Thread currency code validation error: {currencyCodeError.Message}",
                    DomainErrorType.Validation);

            public static DomainError DeletedThreadCannotBeModified() => 
                new DomainError(
                    "Thread.DeletedThreadCannotBeModified",
                    "Deleted thread cannot be modified.");

            public static DomainError AlreadyDeleted() =>
                new DomainError(
                    "Thread.AlreadyDeleted",
                    "Thread has already been deleted.");

            public static DomainError NotDeleted() => 
                new DomainError(
                    "Thread.NotDeleted",
                    "Thread is not deleted.");

        }
    }
}
