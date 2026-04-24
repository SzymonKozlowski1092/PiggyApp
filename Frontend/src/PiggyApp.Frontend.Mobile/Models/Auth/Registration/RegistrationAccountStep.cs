using CommunityToolkit.Mvvm.ComponentModel;

namespace PiggyApp.Frontend.Mobile.Models.Auth.Registration
{
    public partial class RegistrationAccountStep : ObservableObject
    {
        [ObservableProperty]
        public partial string Email { get; set; } = string.Empty;
        [ObservableProperty]
        public partial string Password { get; set; } = string.Empty;
        [ObservableProperty]
        public partial string ConfirmPassword { get; set; } = string.Empty;
    }
}
