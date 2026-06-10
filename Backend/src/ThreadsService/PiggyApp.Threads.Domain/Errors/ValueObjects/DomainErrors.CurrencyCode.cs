using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class CurrencyCode
        {
            public static DomainError Required()
            {
                return new DomainError(
                    "CurrencyCode.Required",
                    "Currency code is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError InvalidLength()
            {
                return new DomainError(
                    "CurrencyCode.InvalidLength",
                    "Currency code must be exactly 3 characters long.",
                    DomainErrorType.Validation);
            }

            public static DomainError InvalidFormat()
            {
                return new DomainError(
                    "CurrencyCode.InvalidFormat",
                    "Currency code must contain only ISO 4217 uppercase letters.",
                    DomainErrorType.Validation);
            }
        }
    }
}
