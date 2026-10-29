namespace PiggyApp.Shared.Abstractions.Services.Currencies.Models
{
    public sealed record CurrencyFxRate(
        string CurrencyIsoCodeFrom,
        string CurrencyIsoCodeTo,
        decimal FxRate)
    {
        /// <summary>The rate date reported by the provider, which may differ from today's date.</summary>
        public DateOnly Date { get; init; }
    }
}
