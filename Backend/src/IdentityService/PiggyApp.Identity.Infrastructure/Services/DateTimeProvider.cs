using PiggyApp.Identity.Application.Abstractions;

namespace PiggyApp.Identity.Infrastructure.Services
{
    internal class DateTimeProvider : IDateTimeProvider
    {
        public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    }
}
