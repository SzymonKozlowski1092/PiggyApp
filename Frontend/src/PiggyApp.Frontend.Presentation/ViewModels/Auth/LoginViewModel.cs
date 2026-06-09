using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.Login;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Auth.Registration;

namespace PiggyApp.Frontend.Presentation.ViewModels.Auth
{
    public partial class LoginViewModel(
        IMediator mediator,
        IShellService shellService,
        IPopupService popupService,
        INavigationService navigationService) : ObservableObject
    {
        [ObservableProperty]
        public partial string Login { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Password { get; set; } = string.Empty;

        [RelayCommand]
        private async Task SignInAsync()
        {
            try
            {
                var result = await mediator.Send(new LoginCommand(Login, Password));
                if (result.IsSuccess)
                {
                    await shellService.SwitchToAppShellAsync();
                }
                else
                {
                    await popupService.ShowInfoAsync(
                        "LoginAsync Failed",
                        result.Error!.Message ?? "Unknown error");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                await popupService.ShowInfoAsync(
                        "Unexpected Error",
                        ex.Message ?? "Unknown error");
            }
        }

        [RelayCommand]
        private async Task GoToRegistrationAsync()
        {
            await navigationService.GoToAsync<RegistrationViewModel>();
        }

        [RelayCommand]
        private async Task GoToEmailVerificationAsync()
        {
            await popupService.ShowAsync<EmailVerificationInputViewModel>();
        }
    }
}
