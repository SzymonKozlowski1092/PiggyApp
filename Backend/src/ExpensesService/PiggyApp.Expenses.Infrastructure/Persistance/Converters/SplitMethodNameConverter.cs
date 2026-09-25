using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PiggyApp.Expenses.Domain.ValueObjects.SplitMethod;

namespace PiggyApp.Expenses.Infrastructure.Persistance.Converters
{
    internal sealed class SplitMethodNameConverter : ValueConverter<SplitMethodName, string>
    {
        public SplitMethodNameConverter()
            : base(splitMethodName => splitMethodName.Value, value => SplitMethodName.Create(value).Value!)
        {
        }
    }
}
