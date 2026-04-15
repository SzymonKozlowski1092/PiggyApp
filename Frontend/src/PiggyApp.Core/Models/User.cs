using PiggyApp.Core.Constants;

namespace PiggyApp.Core.Models
{
    public sealed class User
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public DateTimeOffset? LastLogin { get; set; }

        public Person Person { get; set; } = null!;
        public UserProfile Profile { get; set; } = null!;
        public UserPreferences Preferences { get; set; } = null!;
    }
}
