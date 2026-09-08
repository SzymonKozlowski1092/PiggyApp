using PiggyApp.Expenses.Domain.Constants;

namespace PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits
{
    public sealed record MemberWeight(Guid ThreadMemberId, decimal Weight);

    public sealed record WeightedSplit(IReadOnlyList<MemberWeight> Members) : SplitDefinition
    {
        public override int SplitMethodId => SplitMethodConstants.WeightedId;

        public override IEnumerable<Guid> GetThreadMemberIds() =>
            Members?.Select(member => member?.ThreadMemberId ?? Guid.Empty) ?? [];
    }
}
