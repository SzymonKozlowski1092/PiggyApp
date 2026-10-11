using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class AmountConverter : ValueConverter<Amount, decimal>
    {
        public AmountConverter()
            : base(amount => amount.Value, value => Amount.Create(value).Value!)
        {
        }
    }
}
