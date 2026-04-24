namespace PiggyApp.Frontend.Core.Models
{
    public sealed class Currency
    {
        public int Id { get; set; }
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? Symbol { get; set; }
    }
}
