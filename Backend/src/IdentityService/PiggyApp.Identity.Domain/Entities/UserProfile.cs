namespace PiggyApp.Identity.Domain.Entities
{
    public sealed class UserProfile
    {
        public Guid UserId { get; set; } //PK and FK to User
        public User User { get; set; } = null!;

        public required string Username { get; set; } // Not unique
        public string? AvatarUrl { get; set; }
    }
}
