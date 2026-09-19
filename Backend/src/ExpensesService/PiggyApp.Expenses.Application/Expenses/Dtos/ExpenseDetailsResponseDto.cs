using PiggyApp.Expenses.Application.ExpenseItems.Dtos;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos;
namespace PiggyApp.Expenses.Application.Expenses.Dtos
{
    public sealed record ExpenseDetailsResponseDto(
        Guid Id,
        Guid CreatedByThreadMemberId,
        Guid ThreadId,
        string Name,
        string OriginalCurrencyCode,
        string ThreadCurrencyCode,
        decimal TotalOriginalCurrency,
        decimal TotalThreadCurrency,
        DateTimeOffset ExpenseDate,
        DateTimeOffset LastUpdate,
        IEnumerable<ExpenseItemResponseDto> ExpenseItems,
        IEnumerable<ExpensePayerResponseDto> ExpensePayers);
}
