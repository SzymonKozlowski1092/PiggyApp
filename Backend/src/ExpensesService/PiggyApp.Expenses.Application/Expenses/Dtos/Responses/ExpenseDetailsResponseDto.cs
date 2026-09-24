using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Responses;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Responses;
namespace PiggyApp.Expenses.Application.Expenses.Dtos.Responses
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
        DateTimeOffset UpdatedAt,
        List<ExpenseItemResponseDto> Items,
        List<ExpensePayerResponseDto> Payers);
}
