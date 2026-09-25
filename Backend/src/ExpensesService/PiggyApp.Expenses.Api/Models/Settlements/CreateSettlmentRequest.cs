namespace PiggyApp.Expenses.Api.Models.Settlements
{
    public sealed record CreateSettlmentRequest(
        Guid FromThreadMemberId,
        Guid ToThreadMemberId,
        Guid RecordedByThreadMemberId,
        decimal Amount);
}
