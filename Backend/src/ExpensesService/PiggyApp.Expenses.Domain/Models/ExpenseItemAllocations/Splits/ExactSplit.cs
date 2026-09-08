using PiggyApp.Expenses.Domain.Constants;

namespace PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits
{
    public sealed record MemberAmount(Guid ThreadMemberId, decimal AmountOriginalCurrency);

    public sealed record ExactSplit(IReadOnlyList<MemberAmount> Members) : SplitDefinition
    {
        public override int SplitMethodId => SplitMethodConstants.ExactId;

        public override IEnumerable<Guid> GetThreadMemberIds() =>
            Members?.Select(member => member?.ThreadMemberId ?? Guid.Empty) ?? [];
    }
}
