namespace PiggyApp.Frontend.Core.Models
{
    public sealed class UserProfile
    {
        public Guid UserId { get; set; }

        public string Username { get; set; } = default!;
        public string? AvatarUrl { get; set; }
    }
}
