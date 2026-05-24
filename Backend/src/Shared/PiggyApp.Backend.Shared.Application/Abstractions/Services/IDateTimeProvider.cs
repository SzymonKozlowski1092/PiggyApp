namespace PiggyApp.Backend.Shared.Application.Abstractions.Services
{
    public interface IDateTimeProvider
    {
        DateTimeOffset UtcNow { get; }
    }
}
