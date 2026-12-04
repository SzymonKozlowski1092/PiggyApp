using System.Net.Mail;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.ResetPassword;
using PiggyApp.Frontend.Application.Auth.Commands.SendPasswordReset;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;

namespace PiggyApp.Frontend.Presentation.ViewModels.Auth;

public partial class PasswordResetViewModel(
    IMediator mediator,
    IPopupService popupService,
    INavigationService navigationService) : ObservableObject, IParameterReceiver<string>
{
    private const string SendErrorTitle = "Nie udało się wysłać kodu";
    private const string ConfirmErrorTitle = "Nie udało się zresetować hasła";
    private const string RetryMessage = "Spróbuj ponownie za chwilę.";

    [ObservableProperty] public partial string Email { get; set; } = string.Empty;
    [ObservableProperty] public partial string Code { get; set; } = string.Empty;
    [ObservableProperty] public partial string NewPassword { get; set; } = string.Empty;
    [ObservableProperty] public partial string RepeatNewPassword { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEmailStep))]
    [NotifyCanExecuteChangedFor(nameof(ConfirmResetCommand), nameof(ChangeEmailCommand))]
    public partial bool IsConfirmationStep { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanEdit))]
    [NotifyCanExecuteChangedFor(nameof(SendCodeCommand), nameof(ConfirmResetCommand),
        nameof(ChangeEmailCommand), nameof(GoBackCommand))]
    public partial bool IsBusy { get; set; }

    public bool IsEmailStep => !IsConfirmationStep;
    public bool CanEdit => !IsBusy;
    private bool CanConfirm => IsConfirmationStep && CanEdit;

    public Task Initialize(string email)
    {
        Email = email;
        return Task.CompletedTask;
    }

    [RelayCommand(CanExecute = nameof(CanEdit))]
    private async Task SendCodeAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        try
        {
            var email = Email.Trim();
            if (!MailAddress.TryCreate(email, out var address) || address.Address != email)
            {
                await popupService.ShowErrorAsync("Niepoprawny adres e-mail", "Podaj poprawny adres e-mail.");
                return;
            }

            var result = await mediator.Send(new SendPasswordResetCommand(email));
            if (!result.IsSuccess)
            {
                await popupService.ShowErrorAsync(SendErrorTitle, result.Error?.Message ?? RetryMessage);
                return;
            }

            if (IsConfirmationStep)
            {
                await popupService.ShowInfoAsync("Sprawdź pocztę",
                    "Jeśli konto istnieje, sprawdź wiadomości z kodem resetowania. Wcześniejszy kod może być nadal ważny.");
            }

            Email = email;
            IsConfirmationStep = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await popupService.ShowErrorAsync(SendErrorTitle, RetryMessage);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanConfirm))]
    private async Task ConfirmResetAsync()
    {
        if (!CanConfirm)
            return;

        IsBusy = true;
        try
        {
            if (Code.Length != 6 || !Code.All(char.IsAsciiDigit))
            {
                await popupService.ShowErrorAsync("Niepoprawny kod", "Wpisz sześć cyfr z wiadomości e-mail.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NewPassword) || string.IsNullOrWhiteSpace(RepeatNewPassword))
            {
                await popupService.ShowErrorAsync("Uzupełnij hasło", "Wpisz nowe hasło i powtórz je.");
                return;
            }

            if (NewPassword != RepeatNewPassword)
            {
                await popupService.ShowErrorAsync("Hasła się różnią", "Wpisz to samo hasło w obu polach.");
                return;
            }

            var result = await mediator.Send(new ResetPasswordCommand(Email, Code, NewPassword, RepeatNewPassword));
            if (!result.IsSuccess)
            {
                await popupService.ShowErrorAsync(ConfirmErrorTitle, result.Error?.Message ?? RetryMessage);
                return;
            }

            ClearConfirmation();
            await popupService.ShowInfoAsync("Hasło zostało zmienione", "Możesz zalogować się przy użyciu nowego hasła.");
            await navigationService.GoToAndClearStackAsync<LoginViewModel>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await popupService.ShowErrorAsync(ConfirmErrorTitle, RetryMessage);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanConfirm))]
    private void ChangeEmail()
    {
        ClearConfirmation();
        IsConfirmationStep = false;
    }

    [RelayCommand(CanExecute = nameof(CanEdit))]
    private Task GoBackAsync()
    {
        ClearConfirmation();
        return navigationService.GoBackAsync();
    }

    private void ClearConfirmation()
    {
        Code = string.Empty;
        NewPassword = string.Empty;
        RepeatNewPassword = string.Empty;
    }
}
