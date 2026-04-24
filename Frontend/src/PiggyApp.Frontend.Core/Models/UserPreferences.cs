namespace PiggyApp.Frontend.Core.Models
{
    public sealed class UserPreferences
    {
        public Guid UserId { get; set; } //PK and FK to User

        public Currency Currency { get; set; } = null!;
        public Language Language { get; set; } = null!;
    }
}
