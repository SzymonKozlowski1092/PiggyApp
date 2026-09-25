using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseEvent;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class ExpenseEventDescryptionConverter : ValueConverter<ExpenseEventDescryption, string>
    {
        public ExpenseEventDescryptionConverter()
            : base(expenseEventDescryption => expenseEventDescryption.Value, value => ExpenseEventDescryption.Create(value).Value!)
        {
        }
    }
}
