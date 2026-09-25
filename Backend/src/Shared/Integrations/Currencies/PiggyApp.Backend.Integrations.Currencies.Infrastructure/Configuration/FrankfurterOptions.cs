namespace PiggyApp.Backend.Integrations.Currencies.Infrastructure.Configuration
{
    public sealed class FrankfurterOptions
    {
        public Uri BaseAddress { get; set; } = new("https://api.frankfurter.dev/v2/");

        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
    }
}
