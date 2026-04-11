using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PiggyApp.Mobile.ViewModels.Auth
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial string Login { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Password { get; set; } = string.Empty;

        [RelayCommand]
        private async Task SignInAsync()
        {
            var login = Login;
            var password = Password;
        }
    }
}
