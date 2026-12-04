using System.Globalization;
using System.Net.Mail;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Commands.ChangeEmail;
using PiggyApp.Frontend.Application.Auth.Commands.ChangePassword;
using PiggyApp.Frontend.Application.Auth.Commands.Logout;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.UserProfile.Account.Queries;
using PiggyApp.Frontend.Application.UserProfile.Persons.Commands.ChangePerson;
using PiggyApp.Frontend.Application.UserProfile.Persons.Queries.GetLoggedInPersonQuery;
using PiggyApp.Frontend.Application.UserProfile.Profile.Commands.ChangeUsername;
using PiggyApp.Frontend.Application.UserProfile.Profile.Queries;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Responses;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.Abstractions.Preferences;

namespace PiggyApp.Frontend.Presentation.ViewModels.Settings;

public partial class SettingsViewModel(
    IMediator mediator,
    INavigationService navigationService,
    IShellService shellService,
    IPopupService popupService,
    IThemePreferenceService themePreferenceService,
    ISecureStorageService secureStorage) : ObservableObject
{
    private const string BirthDateFormat = "dd.MM.yyyy";
    private const string EmailCodeSendError = "Nie udało się wysłać kodu";
    private const string EmailChangeError = "Nie udało się zmienić adresu e-mail";
    private const string EmailRefreshHint = "Wybierz „Odśwież dane”, aby zobaczyć aktualny adres.";

    [ObservableProperty] public partial string Username { get; set; } = string.Empty;
    [ObservableProperty] public partial string Email { get; set; } = string.Empty;
    [ObservableProperty] public partial string FirstName { get; set; } = string.Empty;
    [ObservableProperty] public partial string LastName { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanEditPersonalData))]
    public partial string DateOfBirth { get; set; } = string.Empty;
    [ObservableProperty] public partial string Language { get; set; } = string.Empty;
    [ObservableProperty] public partial string Currency { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasLoadError))]
    public partial string LoadError { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanInteract), nameof(CanEditPersonalData))]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanInteract), nameof(CanEditPersonalData), nameof(CanNavigate))]
    public partial bool IsSaving { get; set; }

    [ObservableProperty] public partial bool IsDarkMode { get; set; } = themePreferenceService.IsDarkMode;
    [ObservableProperty] public partial string Title { get; set; } = "Ustawienia";
    [ObservableProperty] public partial string NewEmail { get; set; } = string.Empty;
    [ObservableProperty] public partial string EmailChangeCode { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEmailAddressStep), nameof(IsEmailConfirmationStep))]
    public partial string? PendingEmail { get; private set; }
    [ObservableProperty] public partial string CurrentPassword { get; set; } = string.Empty;
    [ObservableProperty] public partial string NewPassword { get; set; } = string.Empty;
    [ObservableProperty] public partial string RepeatNewPassword { get; set; } = string.Empty;
    [ObservableProperty] public partial string EditedFirstName { get; set; } = string.Empty;
    [ObservableProperty] public partial string EditedLastName { get; set; } = string.Empty;
    [ObservableProperty] public partial string EditedDateOfBirth { get; set; } = string.Empty;
    [ObservableProperty] public partial string EditedUsername { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOverview), nameof(IsAccount), nameof(IsLanguage), nameof(IsChangingEmail),
        nameof(IsEmailAddressStep), nameof(IsEmailConfirmationStep),
        nameof(IsChangingPassword), nameof(IsChangingPerson), nameof(IsChangingUsername), nameof(CanShowRefresh))]
    public partial string Section { get; set; } = "overview";

    public bool IsOverview => Section == "overview";
    public bool IsAccount => Section == "account";
    public bool IsLanguage => Section == "language";
    public bool IsChangingEmail => Section == "change-email";
    public bool IsEmailAddressStep => IsChangingEmail && PendingEmail is null;
    public bool IsEmailConfirmationStep => IsChangingEmail && PendingEmail is not null;
    public bool IsChangingPassword => Section == "change-password";
    public bool IsChangingPerson => Section == "change-person";
    public bool IsChangingUsername => Section == "change-username";
    public bool CanShowRefresh => IsOverview || IsAccount || IsLanguage;
    public bool CanNavigate => !IsSaving;
    public bool CanInteract => !IsBusy && !IsSaving;
    public bool CanEditPersonalData => CanInteract && DateOfBirth.Length > 0;
    public bool HasLoadError => !string.IsNullOrWhiteSpace(LoadError);

    partial void OnIsDarkModeChanged(bool value) => themePreferenceService.IsDarkMode = value;

    [RelayCommand]
    private async Task LoadAsync(CancellationToken ct)
    {
        if (!CanInteract) return;
        IsBusy = true;
        LoadError = string.Empty;
        try
        {
            var errors = new List<string>();
            var account = await mediator.Send(new GetLoggedInAccountQuery(), ct);
            ct.ThrowIfCancellationRequested();
            if (await HandleUnauthorizedAsync(account.Error)) return;
            if (account.IsSuccess) Email = account.Value!.Email;
            else errors.Add(account.Error?.Message ?? "Nie udało się pobrać danych konta.");

            var profile = await mediator.Send(new GetLoggedInUserProfileQuery(), ct);
            ct.ThrowIfCancellationRequested();
            if (await HandleUnauthorizedAsync(profile.Error)) return;
            if (profile.IsSuccess) Username = profile.Value!.Username;
            else errors.Add(profile.Error?.Message ?? "Nie udało się pobrać profilu.");

            var person = await mediator.Send(new GetLoggedInPersonQuery(), ct);
            ct.ThrowIfCancellationRequested();
            if (await HandleUnauthorizedAsync(person.Error)) return;
            if (person.IsSuccess) ApplyPerson(person.Value!);
            else errors.Add(person.Error?.Message ?? "Nie udało się pobrać danych osoby.");

            var preferences = await mediator.Send(new GetLoggedInPreferencesQuery(), ct);
            ct.ThrowIfCancellationRequested();
            if (await HandleUnauthorizedAsync(preferences.Error)) return;
            if (preferences.IsSuccess)
            {
                Language = preferences.Value!.LanguagePreview.Code;
                Currency = preferences.Value.CurrencyPreview.Code;
            }
            else if (preferences.Error?.Code == 404)
            {
                Language = "Nie ustawiono";
                Currency = "Nie ustawiono";
            }
            else errors.Add(preferences.Error?.Message ?? "Nie udało się pobrać preferencji.");
            LoadError = string.Join(Environment.NewLine, errors.Distinct());
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            LoadError = "Nie udało się pobrać ustawień. Spróbuj ponownie.";
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task OpenSectionAsync(string section)
    {
        if (!CanInteract) return;
        if (section == "profile")
        {
            var editRequested = await popupService.ShowAsync<SettingsProfileViewModel, string, bool>(Username);
            if (!editRequested) return;
            section = "change-username";
        }

        switch (section)
        {
            case "change-person":
                if (!CanEditPersonalData) return;
                EditedFirstName = FirstName;
                EditedLastName = LastName;
                EditedDateOfBirth = DateOfBirth;
                break;
            case "change-username":
                EditedUsername = Username;
                break;
            case "change-password":
                ClearPasswords();
                break;
            case "change-email":
                ClearEmailChange();
                break;
        }

        ShowSection(section);
    }

    private void ShowSection(string section)
    {
        Section = section;
        Title = section switch
        {
            "account" => "Konto",
            "language" => "Język",
            "change-person" => "Zmień dane osobowe",
            "change-username" => "Zmień nazwę użytkownika",
            "change-password" => "Zmień hasło",
            "change-email" => "Zmień adres e-mail",
            _ => "Ustawienia"
        };
    }

    [RelayCommand]
    private async Task BackAsync()
    {
        if (!CanNavigate) return;
        if (IsOverview)
        {
            LoadCommand.Cancel();
            await navigationService.GoBackAsync();
        }
        else if (IsChangingEmail || IsChangingPassword || IsChangingPerson)
        {
            ShowSection("account");
            ClearPasswords();
            ClearEmailChange();
        }
        else
        {
            ShowSection("overview");
        }
    }

    [RelayCommand]
    private Task LogoutAsync() => ConfirmLogoutAsync(allDevices: false);

    [RelayCommand]
    private Task LogoutAllDevicesAsync() => ConfirmLogoutAsync(allDevices: true);

    private Task ConfirmLogoutAsync(bool allDevices) =>
        RunAccountActionAsync("Nie udało się wylogować", async () =>
        {
            var title = allDevices ? "Wylogować się ze wszystkich urządzeń?" : "Wylogować się?";
            var message = allDevices
                ? "Aby dalej korzystać z konta na dowolnym urządzeniu, zaloguj się ponownie."
                : "Możesz ponownie zalogować się do swojego konta.";
            if (!await popupService.ShowConfirmAsync(title, message, "Wyloguj", "Anuluj")) return;

            var result = await mediator.Send(new LogoutCommand(allDevices));
            if (!await CheckResultAsync(result, "Nie udało się wylogować")) return;
            ClearEmailChange();
            await shellService.SwitchToAuthShellAsync();
        });

    [RelayCommand]
    private Task SendEmailChangeCodeAsync() =>
        RunAccountActionAsync(EmailCodeSendError, async () =>
        {
            if (!IsChangingEmail) return;

            var isResending = IsEmailConfirmationStep;
            var newEmail = PendingEmail ?? NewEmail.Trim();
            if (newEmail.Length > 254 || !MailAddress.TryCreate(newEmail, out var address) || address.Address != newEmail)
            {
                await popupService.ShowErrorAsync("Niepoprawny adres e-mail", "Podaj poprawny nowy adres e-mail.");
                return;
            }
            if (string.Equals(newEmail, Email, StringComparison.OrdinalIgnoreCase))
            {
                await popupService.ShowErrorAsync("Ten adres jest już używany", "Podaj adres e-mail inny niż obecny adres konta.");
                return;
            }

            var result = await mediator.Send(new SendChangeEmailCommand(newEmail));
            if (!await CheckResultAsync(result, EmailCodeSendError)) return;

            NewEmail = newEmail;
            PendingEmail = newEmail;
            if (isResending)
            {
                EmailChangeCode = string.Empty;
                await popupService.ShowInfoAsync("Sprawdź pocztę", "Wcześniejszy kod może być nadal ważny.");
            }
        });

    [RelayCommand]
    private Task ConfirmEmailChangeAsync() =>
        RunAccountActionAsync(EmailChangeError, async () =>
        {
            if (!IsEmailConfirmationStep) return;
            if (EmailChangeCode.Length != 6 || !EmailChangeCode.All(char.IsAsciiDigit))
            {
                await popupService.ShowErrorAsync("Niepoprawny kod", "Wpisz sześć cyfr z wiadomości e-mail.");
                return;
            }

            var result = await mediator.Send(new ConfirmChangeEmailCommand(EmailChangeCode));
            if (!await CheckResultAsync(result, EmailChangeError)) return;

            ShowSection("account");
            ClearEmailChange();
            var refreshed = await TryRefreshEmailAsync();
            if (!refreshed)
                LoadError = EmailRefreshHint;
            else if (LoadError == EmailRefreshHint)
                LoadError = string.Empty;

            await popupService.ShowInfoAsync("Adres e-mail został zmieniony",
                refreshed ? $"Do następnego logowania użyj adresu {Email}." : EmailRefreshHint);
        });

    [RelayCommand]
    private void EditNewEmail()
    {
        if (!CanInteract || !IsChangingEmail || PendingEmail is null) return;

        NewEmail = PendingEmail;
        EmailChangeCode = string.Empty;
        PendingEmail = null;
    }

    [RelayCommand]
    private Task ChangePasswordAsync() =>
        RunAccountActionAsync("Nie udało się zmienić hasła", async () =>
        {
            if (string.IsNullOrWhiteSpace(CurrentPassword) ||
                string.IsNullOrWhiteSpace(NewPassword) ||
                string.IsNullOrWhiteSpace(RepeatNewPassword))
            {
                await popupService.ShowErrorAsync("Błędy w formularzu", "Uzupełnij wszystkie pola hasła.");
                return;
            }
            if (NewPassword != RepeatNewPassword)
            {
                await popupService.ShowErrorAsync("Błędy w formularzu", "Powtórzone hasło musi być takie samo jak nowe hasło.");
                return;
            }

            var result = await mediator.Send(new ChangePasswordCommand(CurrentPassword, NewPassword, RepeatNewPassword));
            if (!await CheckResultAsync(result, "Nie udało się zmienić hasła")) return;

            ClearPasswords();
            ClearEmailChange();
            await shellService.SwitchToAuthShellAsync();
            await popupService.ShowInfoAsync("Hasło zostało zmienione", "Zaloguj się ponownie, używając nowego hasła.");
        });

    [RelayCommand]
    private Task SavePersonalDataAsync() =>
        RunAccountActionAsync("Nie udało się zapisać danych", async () =>
        {
            var firstName = EditedFirstName.Trim();
            var lastName = EditedLastName.Trim();
            var changedFirstName = firstName == FirstName ? null : firstName;
            var changedLastName = lastName == LastName ? null : lastName;
            if (!IsValidChangedName(changedFirstName) || !IsValidChangedName(changedLastName))
            {
                await popupService.ShowErrorAsync("Błędy w formularzu", "Imię i nazwisko muszą zawierać od 1 do 50 liter.");
                return;
            }

            var dateText = EditedDateOfBirth.Trim();
            DateOnly? changedDate = null;
            if (dateText != DateOfBirth)
            {
                if (!DateOnly.TryParseExact(dateText, BirthDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                    || date == DateOnly.MinValue || date >= DateOnly.FromDateTime(DateTime.UtcNow))
                {
                    await popupService.ShowErrorAsync("Błędy w formularzu",
                        "Podaj datę urodzenia z przeszłości w formacie DD.MM.RRRR.");
                    return;
                }
                changedDate = date;
            }

            if (changedFirstName is null && changedLastName is null && changedDate is null)
            {
                ShowSection("account");
                return;
            }

            var result = await mediator.Send(new ChangePersonCommand(changedFirstName, changedLastName, changedDate));
            if (!await CheckResultAsync(result, "Nie udało się zapisać danych")) return;

            ApplyPerson(result.Value!);
            ShowSection("account");
            await popupService.ShowInfoAsync("Dane osobowe zostały zapisane", "Zaktualizowaliśmy dane na Twoim koncie.");
        });

    [RelayCommand]
    private Task SaveUsernameAsync() =>
        RunAccountActionAsync("Nie udało się zmienić nazwy użytkownika", async () =>
        {
            var username = EditedUsername.Trim();
            if (username.Length is < 2 or > 50)
            {
                await popupService.ShowErrorAsync("Błędy w formularzu", "Nazwa użytkownika musi mieć od 2 do 50 znaków.");
                return;
            }
            if (username == Username)
            {
                ShowSection("overview");
                return;
            }

            var result = await mediator.Send(new ChangeUsernameCommand(username));
            if (!await CheckResultAsync(result, "Nie udało się zmienić nazwy użytkownika")) return;

            Username = result.Value!.Username;
            ShowSection("overview");
            await popupService.ShowInfoAsync("Nazwa użytkownika została zmieniona", Username);
        });

    private static bool IsValidChangedName(string? name) =>
        name is null || (name.Length is >= 1 and <= 50 && name.All(char.IsLetter));

    private void ApplyPerson(PersonResponseDto person)
    {
        FirstName = person.FirstName;
        LastName = person.LastName;
        DateOfBirth = person.DateOfBirth.ToString(BirthDateFormat, CultureInfo.InvariantCulture);
    }

    private void ClearPasswords()
    {
        CurrentPassword = string.Empty;
        NewPassword = string.Empty;
        RepeatNewPassword = string.Empty;
    }

    private void ClearEmailChange()
    {
        NewEmail = string.Empty;
        EmailChangeCode = string.Empty;
        PendingEmail = null;
    }

    private async Task<bool> TryRefreshEmailAsync()
    {
        try
        {
            var account = await mediator.Send(new GetLoggedInAccountQuery());
            if (!account.IsSuccess) return false;

            Email = account.Value!.Email;
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.GetType().Name);
            return false;
        }
    }

    private async Task RunAccountActionAsync(string errorTitle, Func<Task> action)
    {
        if (!CanInteract) return;
        IsSaving = true;
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.GetType().Name);
            await popupService.ShowErrorAsync(errorTitle, "Spróbuj ponownie za chwilę.");
        }
        finally { IsSaving = false; }
    }

    private async Task<bool> CheckResultAsync(Result result, string errorTitle)
    {
        if (result.IsSuccess) return true;
        if (!await HandleUnauthorizedAsync(result.Error))
            await popupService.ShowErrorAsync(errorTitle, result.Error?.Message ?? "Spróbuj ponownie za chwilę.");
        return false;
    }

    private async Task<bool> HandleUnauthorizedAsync(AppError? error)
    {
        if (error?.Code != 401) return false;
        if (IsBusy) LoadError = "Nie udało się potwierdzić sesji. Odśwież dane lub zaloguj się ponownie.";
        if (await popupService.ShowConfirmAsync("Zalogować się ponownie?",
            "Nie udało się potwierdzić sesji. Możesz zalogować się ponownie albo spróbować jeszcze raz.",
            "Zaloguj się", "Anuluj"))
        {
            await secureStorage.ClearAuthSessionAsync();
            ClearPasswords();
            ClearEmailChange();
            await shellService.SwitchToAuthShellAsync();
        }
        return true;
    }
}

