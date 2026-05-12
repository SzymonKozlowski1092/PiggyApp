namespace PiggyApp.UserProfile.Domain.Entities
{
    public sealed class Profile
    {
        public Guid UserId { get; set; }

        public required string Username { get; set; } // Not unique
        public string? AvatarUrl { get; set; }
    }
}
