using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ProfilePairKey
        {
            public static DomainError Required() =>
                new(
                    "ProfilePairKey.Required",
                    "Profile pair key is required.",
                    DomainErrorType.Validation);

            public static DomainError ProfileIdRequired() =>
                new(
                    "ProfilePairKey.ProfileIdRequired",
                    "Both profile IDs are required.",
                    DomainErrorType.Validation);

            public static DomainError ProfilesMustBeDifferent() =>
                new(
                    "ProfilePairKey.ProfilesMustBeDifferent",
                    "Profile pair key requires two different profiles.",
                    DomainErrorType.Validation);

            public static DomainError InvalidFormat() =>
                new(
                    "ProfilePairKey.InvalidFormat",
                    "Profile pair key has an invalid format.",
                    DomainErrorType.Validation);

            public static DomainError NotCanonical() =>
                new(
                    "ProfilePairKey.NotCanonical",
                    "Profile pair key is not in canonical order.",
                    DomainErrorType.Validation);
        }
    }
}
