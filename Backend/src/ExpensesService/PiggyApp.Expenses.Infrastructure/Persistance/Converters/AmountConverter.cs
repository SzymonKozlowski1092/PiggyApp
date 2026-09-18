using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class AmountConverter : ValueConverter<Amount, decimal>
    {
        // Currency precision belongs to the aggregate; the column stores only the amount.
        public AmountConverter()
            : base(amount => amount.Value, value => Amount.Create(value).Value!)
        {
        }
    }
}
