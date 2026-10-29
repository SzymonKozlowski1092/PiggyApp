namespace PiggyApp.Shared.Utils.Application.Abstractions.Services
{
    public interface IDateTimeProvider
    {
        DateTimeOffset UtcNow { get; }
    }
}
