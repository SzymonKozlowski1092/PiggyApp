using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class Thread
        {
            public static DomainError ThreadTypeIdRequired()
            {
                return new DomainError(
                    "Thread.ThreadTypeIdRequired",
                    "Thread type ID is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError NameValidationError(DomainError nameError)
            {
                return new DomainError(
                    $"Thread.{nameError.Code}",
                    $"Thread name validation error: {nameError.Message}",
                    DomainErrorType.Validation);
            }

            public static DomainError CurrencyCodeValidationError(DomainError currencyCodeError)
            {
                return new DomainError(
                    $"Thread.{currencyCodeError.Code}",
                    $"Thread currency code validation error: {currencyCodeError.Message}",
                    DomainErrorType.Validation);
            }

            public static DomainError DeletedThreadCannotBeModified()
            {
                return new DomainError(
                    "Thread.DeletedThreadCannotBeModified",
                    "Deleted thread cannot be modified.");
            }

            public static DomainError AlreadyDeleted()
            {
                return new DomainError(
                    "Thread.AlreadyDeleted",
                    "Thread has already been deleted.");
            }

            public static DomainError NotDeleted()
            {
                return new DomainError(
                    "Thread.NotDeleted",
                    "Thread is not deleted.");
            }
        }
    }
}
