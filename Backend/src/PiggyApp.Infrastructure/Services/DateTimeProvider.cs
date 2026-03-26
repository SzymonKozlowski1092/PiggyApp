using PiggyApp.Application.Abstractions;

namespace PiggyApp.Infrastructure.Services
{
    internal class DateTimeProvider : IDateTimeProvider
    {
        public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    }
}
