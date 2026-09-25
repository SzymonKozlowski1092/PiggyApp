using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.Register;
using PiggyApp.Frontend.Application.Auth.Commands.SendEmailVerificationCode;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.Models.Auth.Registration;
using PiggyApp.Frontend.Presentation.Validation;
using PiggyApp.Frontend.Presentation.ViewModels.Auth.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Auth.Registration
{
    public partial class RegistrationViewModel(
        IMediator mediator,
        IPopupService popupService,
        INavigationService navigationService,
        IValidator<RegistrationModel> accountValidator) : ObservableObject
    {
        [ObservableProperty]
        public partial RegistrationModel AccountData { get; set; } = new();

        [RelayCommand]
        private Task BackToLoginAsync() => navigationService.GoToAndClearStackAsync<LoginViewModel>();

        [RelayCommand]
        private async Task RegisterAsync()
        {
            try
            {
                AccountData.Email = AccountData.Email.Trim();
                var result = accountValidator.Validate(AccountData);
                if (!result.IsValid)
                {
                    await popupService.ShowInfoAsync(
                            "Błędy w formularzu",
                            string.Join(Environment.NewLine, result.Errors));
                    return;
                }

                var registrationResult = await mediator.Send(new RegisterCommand(
                    AccountData.Email,
                    AccountData.Password));
                if (!registrationResult.IsSuccess)
                {
                    await popupService.ShowErrorAsync(
                        "Nie można zarejestrować konta",
                        registrationResult.Error?.Message ?? "Wystąpił nieznany błąd.");
                    return;
                }

                var sendCodeResult = await mediator.Send(new SendEmailVerificationCodeCommand(AccountData.Email));

                await navigationService.GoToAndClearStackAsync<LoginViewModel>();
                await navigationService.GoToAsync<VerifyEmailViewModel, EmailToVerifyParameter>(new(AccountData.Email));

                if (!sendCodeResult.IsSuccess)
                {
                    AccountData = new();
                    await popupService.ShowErrorAsync(
                        "Nie udało się wysłać kodu",
                        $"Konto zostało utworzone, ale nie wysłaliśmy kodu weryfikacyjnego. {sendCodeResult.Error?.Message ?? "Możesz wysłać kod ponownie na ekranie weryfikacji."}");
                    return;
                }

                await popupService.ShowInfoAsync(
                    "Pomyślnie utworzono konto",
                    "Wysłaliśmy 6-cyfrowy kod na twój adres email w celu weryfikacji.");

                AccountData = new();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                await popupService.ShowErrorAsync(
                    "Nie można zarejestrować konta",
                    "Wystąpił nieoczekiwany błąd. Spróbuj ponownie za chwilę.");
            }
        }
    }
}
