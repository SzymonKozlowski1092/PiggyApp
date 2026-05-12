namespace PiggyApp.UserProfile.Domain.Entities
{
    public sealed class Currency
    {
        public int Id { get; set; }
        public required string Code { get; set; } // ISO 4217 
        public required string Name { get; set; }
        public string? Symbol { get; set; }
    }
}