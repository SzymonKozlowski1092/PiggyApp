using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.Register;
using PiggyApp.Frontend.Application.Auth.Commands.SendEmailVerificationCode;
using PiggyApp.Frontend.Mobile.Models.Auth.Registration;
using PiggyApp.Frontend.Mobile.Popups.Common.Dialog;
using PiggyApp.Frontend.Mobile.Validation;
using PiggyApp.Frontend.Mobile.Views;
using PiggyApp.Frontend.Mobile.Views.Auth;
using PiggyApp.Frontend.Mobile.Views.Auth.Registration;

namespace PiggyApp.Frontend.Mobile.ViewModels.Auth.Registration
{
    public partial class RegistrationViewModel(
        IMediator mediator,
        IValidator<RegistrationAccountStep> accountValidator,
        IValidator<RegistrationPersonStep> personValidator,
        IValidator<RegistrationProfileStep> profileValidator) : ObservableObject
    {
        [ObservableProperty]
        public partial RegistrationAccountStep AccountData { get; set; } = new();
        [ObservableProperty]
        public partial RegistrationPersonStep PersonData { get; set; } = new();
        [ObservableProperty]
        public partial RegistrationProfileStep ProfileData { get; set; } = new();

        public DateTime MaxDateOfBirth => DateTime.Today.AddYears(-2);

        [RelayCommand]
        private async Task EndFirstStepAsync()
        {
            var result = accountValidator.Validate(AccountData);
            if (!result.IsValid)
            {
                Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                        "Błędy w formularzu",
                        string.Join(Environment.NewLine, result.Errors)));
                return;
            }

            await Shell.Current.GoToAsync(nameof(RegistrationSecondStepPage));
        }

        [RelayCommand]
        private async Task EndSecondStepAsync()
        {
            var result = personValidator.Validate(PersonData);
            if (!result.IsValid)
            {
                Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                        "Błędy w formularzu",
                        string.Join(Environment.NewLine, result.Errors)));
                return;
            }

            await Shell.Current.GoToAsync(nameof(RegistrationThirdStepPage));
        }

        [RelayCommand]
        private async Task EndThirdStepAsync()
        {
            var result = profileValidator.Validate(ProfileData);
            if (!result.IsValid)
            {
                Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                        "Błędy w formularzu",
                        string.Join(Environment.NewLine, result.Errors)));
                return;
            }

            var registrationResult = await mediator.Send(new RegisterCommand(
                AccountData.Email,
                AccountData.Password,
                PersonData.FirstName,
                PersonData.LastName,
                DateOnly.FromDateTime(PersonData.DateOfBirth),
                ProfileData.Username,
                ProfileData.CurrencyId,
                ProfileData.LanguageId));
            if (!registrationResult.IsSuccess)
            {
                Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                    "Nie można zarejestrować konta",
                    registrationResult.ErrorMessage ?? "Wystąpił nieznany błąd"));
                return;
            }

            await mediator.Send(new SendEmailVerificationCodeCommand(AccountData.Email));

            await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
            await Shell.Current.GoToAsync(nameof(VerifyEmailPage), new Dictionary<string, object>
            {
                ["Email"] = AccountData.Email
            });

            Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                "Pomyślnie utworzono konto, dziękujemy :)",
                "Wysłaliśmy 6-cyfrowy kod na twój adres email w celu weryfikacji."));

            AccountData = new();
            PersonData = new();
            ProfileData = new();
        }
    }
}
