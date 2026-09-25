using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseEvent;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class ExpenseEventCodeConverter : ValueConverter<ExpenseEventCode, string>
    {
        public ExpenseEventCodeConverter()
            : base(expenseEventCode => expenseEventCode.Value, value => ExpenseEventCode.Create(value).Value!)
        {
        }
    }
}
