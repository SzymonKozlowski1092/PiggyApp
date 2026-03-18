namespace PiggyApp.Domain.Entities
{
    public sealed class UserPreferences
    {
        public Guid UserId { get; set; } //PK and FK to User
        public User User { get; set; } = null!;

        public int CurrencyId { get; set; }
        public Currency Currency { get; set; } = null!;

        public int LanguageId { get; set; }
        public Language Language { get; set; } = null!;
    }
}
