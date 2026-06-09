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
        private async Task RegisterAsync()
        {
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
                await popupService.ShowInfoAsync(
                    "Nie można zarejestrować konta",
                    registrationResult.Error!.Message ?? "Wystąpił nieznany błąd");
                return;
            }

            await mediator.Send(new SendEmailVerificationCodeCommand(AccountData.Email));

            await navigationService.GoToAndClearStackAsync<LoginViewModel>();
            await navigationService.GoToAsync<VerifyEmailViewModel, EmailToVerifyParameter>(new(AccountData.Email));

            await popupService.ShowInfoAsync(
                "Pomyślnie utworzono konto, dziękujemy :)",
                "Wysłaliśmy 6-cyfrowy kod na twój adres email w celu weryfikacji.");

            AccountData = new();
        }
    }
}
