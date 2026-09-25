using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class FxRateConverter : ValueConverter<FxRate, decimal>
    {
        public FxRateConverter()
            : base(fxRate => fxRate.Value, value => FxRate.Create(value).Value!)
        {
        }
    }
}
