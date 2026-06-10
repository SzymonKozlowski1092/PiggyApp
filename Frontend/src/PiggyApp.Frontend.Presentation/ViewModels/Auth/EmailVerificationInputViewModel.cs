using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.SendEmailVerificationCode;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.Common;
using PiggyApp.Frontend.Presentation.ViewModels.Auth.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Auth
{
    public partial class EmailVerificationInputViewModel(
        IPopupController<Nothing> popupController, 
        IPopupService popupService,
        INavigationService navigationService,
        IMediator mediator) : ObservableObject
    {
        [ObservableProperty]
        public partial string Email {  get; set; } = string.Empty;

        [RelayCommand]
        private async Task NextAsync()
        {
            if (!IsEmailValid(Email))
            {
                await popupService.ShowErrorAsync(
                    "Niepoprawny adres email",
                    "Wpisz poprawny adres email.");
                return;
            }

            try
            {
                var sendEmailResult = await mediator.Send(new SendEmailVerificationCodeCommand(Email));
                if (!sendEmailResult.IsSuccess)
                {

                    await popupService.ShowErrorAsync(
                        "Nie udało się wysłać kodu",
                        sendEmailResult.Error?.Message ?? "Spróbuj ponownie za chwilę.");
                    return;
                }

                await popupController.CloseAsync(Nothing.Value);
                await navigationService.GoToAsync<VerifyEmailViewModel, EmailToVerifyParameter>(new (Email));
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
        private async Task CancelAsync()
        { 
            await popupController.CloseAsync(Nothing.Value);
        }

        private bool IsEmailValid(string email)
        {
            return !string.IsNullOrWhiteSpace(email)
                   && System.Text.RegularExpressions.Regex.IsMatch(
                       email,
                       @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
