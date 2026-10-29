using PiggyApp.Shared.Utils.Application.Abstractions.Services;

namespace PiggyApp.Shared.Utils.Infrastructure.Services
{
    public class DateTimeProvider : IDateTimeProvider
    {
        public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    }
}
