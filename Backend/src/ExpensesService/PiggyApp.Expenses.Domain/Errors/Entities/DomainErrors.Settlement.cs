using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class Settlement
        {
            public static DomainError ThreadIdRequired() =>
                new DomainError("Settlement.ThreadIdRequired", "ThreadId is required.");

            public static DomainError FromThreadMemberIdRequired() =>
                new DomainError("Settlement.FromThreadMemberIdRequired", "FromThreadMemberId is required.");
            
            public static DomainError ToThreadMemberIdRequired() =>
                new DomainError("Settlement.ToThreadMemberIdRequired", "ToThreadMemberId is required.");
            
            public static DomainError RecordedByThreadMemberIdRequired() =>
                new DomainError("Settlement.RecordedByThreadMemberIdRequired", "RecordedByThreadMemberId is required.");
            
            public static DomainError AmountMustBeGreaterThanZero() =>
                new DomainError("Settlement.AmountMustBeGreaterThanZero", "Amount must be greater than zero.");

            public static DomainError CanBeModifiedOnlyBySenderOrReceiver() =>
                new DomainError("Settlement.CanBeModifiedOnlyBySenderOrReceiver",
                    "Settlement can be created or modified only by sender or receiver");
        }
    }
}
