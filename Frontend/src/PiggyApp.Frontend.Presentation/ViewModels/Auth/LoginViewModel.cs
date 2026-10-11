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
            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            {
                await popupService.ShowErrorAsync(
                    "Brak danych logowania",
                    "Podaj email oraz hasło.");
                return;
            }

            try
            {
                var result = await mediator.Send(new LoginCommand(Login.Trim(), Password));
                if (result.IsSuccess)
                {
                    Password = string.Empty;
                    await shellService.SwitchToAppShellAsync();
                }
                else
                {
                    await popupService.ShowErrorAsync(
                        "Nie udało się zalogować",
                        result.Error?.Message ?? "Sprawdź dane i spróbuj ponownie.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                await popupService.ShowErrorAsync(
                    "Nie udało się zalogować",
                    "Wystąpił nieoczekiwany błąd. Spróbuj ponownie za chwilę.");
            }
        }

        [RelayCommand]
        private Task ForgotPasswordAsync()
        {
            // Figma adaptation: Identity has no forgot-password/reset-password endpoint.
            return popupService.ShowInfoAsync("Odzyskiwanie hasła", "Odzyskiwanie hasła nie jest obecnie dostępne w aplikacji.");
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
