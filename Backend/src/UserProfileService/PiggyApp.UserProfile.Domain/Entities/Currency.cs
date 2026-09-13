namespace PiggyApp.UserProfile.Domain.Entities
{
    public sealed class Currency
    {
        public int Id { get; private set; }
        public string Code { get; private set; } = null!; // ISO 4217 
        public string Name { get; private set; } = null!;
        public string? Symbol { get; private set; }
        public int Precision { get; private set; }

        private Currency() { }

        private Currency(int id, string code, string name, string? symbol, int precision)
        {
            Id = id;
            Code = code;
            Name = name;
            Symbol = symbol;
            Precision = precision;
        }

        public static Currency CreateSeed(
            int id,
            string code,
            string name,
            string? symbol,
            int precision)
        {
            if (precision is < 0 or > 4)
                throw new ArgumentOutOfRangeException(nameof(precision), "Currency precision must be between 0 and 4.");

            return new Currency(id, code, name, symbol, precision);
        }
    }
}
