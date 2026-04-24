namespace PiggyApp.Frontend.Mobile.Models.Auth.Registration
{
    public sealed class RegistrationPersonStep
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; } = new DateTime(2000, 1, 1);
    }
}
