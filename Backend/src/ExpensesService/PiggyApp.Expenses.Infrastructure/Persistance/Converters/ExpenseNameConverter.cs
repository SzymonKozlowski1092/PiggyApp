using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Expenses.Domain.ValueObjects.Expense;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class ExpenseNameConverter : ValueConverter<ExpenseName, string>
    {
        public ExpenseNameConverter()
            : base(expenseName => expenseName.Value, value => ExpenseName.Create(value).Value!)
        {
        }
    }
}
