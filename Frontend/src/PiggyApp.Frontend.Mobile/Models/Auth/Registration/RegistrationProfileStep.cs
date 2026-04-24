namespace PiggyApp.Frontend.Mobile.Models.Auth.Registration
{
    public sealed class RegistrationProfileStep
    {
        public string Username { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public int CurrencyId { get; set; } = 1;
        public int LanguageId { get; set; } = 1;

    }
}
