namespace PiggyApp.Backend.Shared.Application.Services.Abstractions
{
    public interface IDateTimeProvider
    {
        DateTimeOffset UtcNow { get; }
    }
}
