using PiggyApp.Expenses.Domain.Constants;

namespace PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits
{
    public sealed record EqualSplit(IReadOnlyList<Guid> ThreadMemberIds) : SplitDefinition
    {
        public override int SplitMethodId => SplitMethodConstants.EqualId;

        public override IEnumerable<Guid> GetThreadMemberIds() => ThreadMemberIds ?? [];
    }
}
