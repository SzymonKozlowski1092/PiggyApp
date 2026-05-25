namespace PiggyApp.UserProfile.Domain.Entities
{
    public sealed class Currency
    {
        public int Id { get; private set; }
        public string Code { get; private set; } = null!; // ISO 4217 
        public string Name { get; private set; } = null!;
        public string? Symbol { get; private set; }

        private Currency() { }

        private Currency(int id, string code, string name, string? symbol)
        {
            Id = id;
            Code = code;
            Name = name;
            Symbol = symbol;
        }

        public static Currency CreateSeed(
            int id,
            string code,
            string name,
            string? symbol)
        {
            return new Currency(id, code, name, symbol);
        }
    }
}