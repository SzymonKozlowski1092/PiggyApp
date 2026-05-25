using PiggyApp.Backend.Shared.Application.Abstractions.Services;

namespace PiggyApp.Backend.Shared.Application.Services
{
    public class DateTimeProvider : IDateTimeProvider
    {
        public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    }
}
