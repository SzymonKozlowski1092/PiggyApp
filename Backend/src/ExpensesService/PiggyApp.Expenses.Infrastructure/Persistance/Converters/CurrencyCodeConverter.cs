using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Backend.Shared.Domain.ValueObjects;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class CurrencyCodeConverter : ValueConverter<CurrencyCode, string>
    {
        public CurrencyCodeConverter()
            : base(currencyCode => currencyCode.Value, value => CurrencyCode.Create(value).Value!)
        {
        }
    }
}
