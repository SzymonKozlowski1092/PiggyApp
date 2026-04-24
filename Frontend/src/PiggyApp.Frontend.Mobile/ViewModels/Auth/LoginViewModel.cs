using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.Login;
using PiggyApp.Frontend.Mobile.Abstractions.Common.Navigation;
using PiggyApp.Frontend.Mobile.Popups.Common.Auth;
using PiggyApp.Frontend.Mobile.Popups.Common.Dialog;
using PiggyApp.Frontend.Mobile.Views.Auth.Registration;

namespace PiggyApp.Frontend.Mobile.ViewModels.Auth
{
    public partial class LoginViewModel(
        IMediator mediator,
        IRootPageService navigationService) : ObservableObject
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
                    navigationService.SetRootPage(new AppShell());
                }
                else
                {
                    Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                        "LoginAsync Failed",
                        result.ErrorMessage ?? "Unknown error"));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                await Shell.Current.CurrentPage.ShowPopupAsync(new PopupDialogInfoPage(
                        "Unexpected Error",
                        ex.Message ?? "Unknown error"));
            }
        }

        [RelayCommand]
        private async Task GoToRegistrationAsync()
        {
            await Shell.Current.GoToAsync(nameof(RegistrationFirstStepPage));
        }

        [RelayCommand]
        private async Task GoToEmailVerificationAsync()
        {
            await Shell.Current.CurrentPage.ShowPopupAsync(new EmailVerificationInputPopup(new EmailVerificationInputViewModel(mediator)));
        }
    }
}
