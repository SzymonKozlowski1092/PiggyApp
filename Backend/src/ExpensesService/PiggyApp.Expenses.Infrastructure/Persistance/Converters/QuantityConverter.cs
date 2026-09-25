using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class QuantityConverter : ValueConverter<Quantity, decimal>
    {
        public QuantityConverter()
            : base(quantity => quantity.Value, value => Quantity.Create(value).Value!)
        {
        }
    }
}
