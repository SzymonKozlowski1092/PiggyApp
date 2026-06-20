using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ContactName
        {
            public static DomainError Required() =>
                new(
                    "ContactName.Required",
                    "Contact name is required.",
                    DomainErrorType.Validation);

            public static DomainError TooLong() =>
                new(
                    "ContactName.TooLong",
                    "Contact name must be at most 100 characters long.",
                    DomainErrorType.Validation);

            public static DomainError InvalidCharacters() =>
                new(
                    "ContactName.InvalidCharacters",
                    "Contact name contains invalid characters.",
                    DomainErrorType.Validation);
        }
    }
}
