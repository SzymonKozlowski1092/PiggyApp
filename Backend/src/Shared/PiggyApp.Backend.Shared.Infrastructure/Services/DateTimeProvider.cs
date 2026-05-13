using PiggyApp.Backend.Shared.Application.Services.Abstractions;

namespace PiggyApp.Backend.Shared.Application.Services
{
    public class DateTimeProvider : IDateTimeProvider
    {
        public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    }
}
