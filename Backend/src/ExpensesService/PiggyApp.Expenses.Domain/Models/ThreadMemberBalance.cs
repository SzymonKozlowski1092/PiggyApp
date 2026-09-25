namespace PiggyApp.Expenses.Domain.Models
{
    public sealed record ThreadMemberBalance(
        Guid ThreadMemberId,
        decimal Balance);
}
