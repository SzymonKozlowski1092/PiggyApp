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

        public async Task Initialize(EmailToVerifyParameter parameter)
        {
            Email = parameter.Email;
        }

        [RelayCommand]
        private async Task VerifyEmailAsync()
        {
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
                await popupService.ShowInfoAsync(
                    "Twoje konto zostało aktywowane",
                    "Możesz teraz zalogować się do swojego konta.");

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
