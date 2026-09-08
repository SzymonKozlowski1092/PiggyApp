using PiggyApp.Expenses.Domain.Constants;

namespace PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits
{
    public sealed record MemberPercentage(Guid ThreadMemberId, decimal Percentage);

    public sealed record PercentageSplit(IReadOnlyList<MemberPercentage> Members) : SplitDefinition
    {
        public override int SplitMethodId => SplitMethodConstants.PercentageId;

        public override IEnumerable<Guid> GetThreadMemberIds() =>
            Members?.Select(member => member?.ThreadMemberId ?? Guid.Empty) ?? [];
    }
}
