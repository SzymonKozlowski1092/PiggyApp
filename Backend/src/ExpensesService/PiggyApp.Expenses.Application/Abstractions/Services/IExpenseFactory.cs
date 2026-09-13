using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Application.Abstractions.Services
{
    public interface IExpenseFactory
    {
        Task<ApplicationResult<Expense>> CreateAsync(
            string name,
            string originalCurrencyCode,
            string threadCurrencyCode,
            decimal fxRateOriginalToThread,
            DateTimeOffset expenseDate,
            Guid createdByThreadMemberId,
            Guid threadId,
            DateTimeOffset? createdAt = null,
            CancellationToken cancellationToken = default);
    }
}
