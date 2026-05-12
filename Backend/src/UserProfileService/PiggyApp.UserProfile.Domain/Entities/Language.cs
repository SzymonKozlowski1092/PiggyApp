namespace PiggyApp.UserProfile.Domain.Entities
{
    public sealed class Language
    {
        public int Id { get; set; }
        public required string Code { get; set; } // ISO 639-1
        public required string Name { get; set; }
        public string? NativeName { get; set; }
        public bool IsActive { get; set; } = true;
    }
}