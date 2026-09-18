using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class SplitWeightConverter : ValueConverter<SplitWeight, decimal>
    {
        public SplitWeightConverter()
            : base(splitWeight => splitWeight.Value, value => SplitWeight.Create(value).Value!)
        {
        }
    }
}
