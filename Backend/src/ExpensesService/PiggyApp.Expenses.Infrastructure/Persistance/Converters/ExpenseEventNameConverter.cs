using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseEvent;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class ExpenseEventNameConverter : ValueConverter<ExpenseEventName, string>
    {
        public ExpenseEventNameConverter()
            : base(expenseEventName => expenseEventName.Value, value => ExpenseEventName.Create(value).Value!)
        {
        }
    }
}
