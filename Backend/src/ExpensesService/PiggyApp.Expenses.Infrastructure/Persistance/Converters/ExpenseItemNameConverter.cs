using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class ExpenseItemNameConverter : ValueConverter<ExpenseItemName, string>
    {
        public ExpenseItemNameConverter()
            : base(expenseItemName => expenseItemName.Value, value => ExpenseItemName.Create(value).Value!)
        {
        }
    }
}
