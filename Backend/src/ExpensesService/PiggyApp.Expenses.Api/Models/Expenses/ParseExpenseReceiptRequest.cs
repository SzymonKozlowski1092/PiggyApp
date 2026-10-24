namespace PiggyApp.Expenses.Api.Models.Expenses;

public sealed class ParseExpenseReceiptRequest
{
    public IFormFile? ReceiptPhoto { get; init; }
}
