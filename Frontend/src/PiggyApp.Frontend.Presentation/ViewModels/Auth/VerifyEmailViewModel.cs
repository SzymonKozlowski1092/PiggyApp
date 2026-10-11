using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.ConfirmEmail;
using PiggyApp.Frontend.Application.Auth.Commands.SendEmailVerificationCode;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Auth.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Auth
{
    public partial class VerifyEmailViewModel(
        IMediator mediator,
        IPopupService popupService,
        INavigationService navigationService) : ObservableObject, IParameterReceiver<EmailToVerifyParameter>
    {
        [ObservableProperty]
        public partial string Email { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Code { get; set; } = string.Empty;

        public Task Initialize(EmailToVerifyParameter parameter)
        {
            Email = parameter.Email;
            Code = string.Empty;
            return Task.CompletedTask;
        }

        [RelayCommand]
        private async Task VerifyEmailAsync()
        {
            if (Code.Length != 6 || !Code.All(char.IsAsciiDigit))
            {
                await popupService.ShowErrorAsync("Niepełny kod", "Wpisz sześć cyfr z wiadomości email.");
                return;
            }
            try
            {
                var result = await mediator.Send(new ConfirmEmailCommand(Email, Code));
                if(!result.IsSuccess)
                {
                    await popupService.ShowErrorAsync(
                        "Nie udało się potwierdzić adresu email",
                        result.Error?.Message ?? "Spróbuj ponownie za chwilę.");
                    
                    Code = string.Empty;

                    return;
                }

                await navigationService.GoToAndClearStackAsync<LoginViewModel>();
                await navigationService.GoToAsync<RegistrationCompleteViewModel>();

                Code = string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                await popupService.ShowErrorAsync(
                    "Nie udało się potwierdzić adresu email",
                    "Wystąpił nieoczekiwany błąd. Spróbuj ponownie za chwilę.");
            }
        }

        [RelayCommand]
        private async Task ResendCodeAsync()
        {
            try
            {
                var result = await mediator.Send(new SendEmailVerificationCodeCommand(Email));
                if (!result.IsSuccess)
                {
                    await popupService.ShowErrorAsync(
                        "Nie udało się wysłać kodu",
                        result.Error?.Message ?? "Spróbuj ponownie za chwilę.");
                    return;
                }

                await popupService.ShowInfoAsync(
                    "Kod został wysłany ponownie",
                    "Sprawdź swoją skrzynkę pocztową.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                await popupService.ShowErrorAsync(
                    "Nie udało się wysłać kodu",
                    "Wystąpił nieoczekiwany błąd. Spróbuj ponownie za chwilę.");
            }
        }

        [RelayCommand]
        private async Task CancelEmailVerificationAsync()
        {
            await navigationService.GoToAndClearStackAsync<LoginViewModel>();
        }
    }
}
