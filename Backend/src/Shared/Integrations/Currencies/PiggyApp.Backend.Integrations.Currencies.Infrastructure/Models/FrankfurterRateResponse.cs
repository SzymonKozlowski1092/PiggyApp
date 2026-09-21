using System.Text.Json.Serialization;

namespace PiggyApp.Backend.Integrations.CurrenciesService.Models
{
    internal sealed class FrankfurterRateResponse
    {
        [JsonPropertyName("date")]
        public DateOnly Date { get; init; }

        [JsonPropertyName("base")]
        public string? Base { get; init; }

        [JsonPropertyName("quote")]
        public string? Quote { get; init; }

        [JsonPropertyName("rate")]
        public decimal Rate { get; init; }
    }
}
