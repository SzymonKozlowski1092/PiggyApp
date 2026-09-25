using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.Logout;
using PiggyApp.Frontend.Application.UserProfile.Account.Queries;
using PiggyApp.Frontend.Application.UserProfile.Persons.Queries.GetLoggedInPersonQuery;
using PiggyApp.Frontend.Application.UserProfile.Profile.Queries;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.Abstractions.Preferences;
using PiggyApp.Frontend.Presentation.Common;

namespace PiggyApp.Frontend.Presentation.ViewModels.Settings;

public partial class SettingsViewModel(
    IMediator mediator,
    INavigationService navigationService,
    IShellService shellService,
    IPopupService popupService,
    IThemePreferenceService themePreferenceService) : ObservableObject
{
    [ObservableProperty] public partial string Username { get; set; } = string.Empty;
    [ObservableProperty] public partial string Email { get; set; } = string.Empty;
    [ObservableProperty] public partial string FirstName { get; set; } = string.Empty;
    [ObservableProperty] public partial string LastName { get; set; } = string.Empty;
    [ObservableProperty] public partial string DateOfBirth { get; set; } = string.Empty;
    [ObservableProperty] public partial string Language { get; set; } = string.Empty;
    [ObservableProperty] public partial string Currency { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasLoadError))]
    public partial string LoadError { get; set; } = string.Empty;
    [ObservableProperty] public partial bool IsBusy { get; set; }
    [ObservableProperty] public partial bool IsDarkMode { get; set; } = themePreferenceService.IsDarkMode;
    [ObservableProperty] public partial string UnavailableMessage { get; set; } = string.Empty;
    [ObservableProperty] public partial string Title { get; set; } = "Ustawienia";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOverview), nameof(IsAccount), nameof(IsLanguage), nameof(IsUnavailable))]
    public partial string Section { get; set; } = "overview";

    public bool IsOverview => Section == "overview";
    public bool IsAccount => Section == "account";
    public bool IsLanguage => Section == "language";
    public bool IsUnavailable => Section == "unavailable";
    public bool HasLoadError => !string.IsNullOrWhiteSpace(LoadError);

    partial void OnIsDarkModeChanged(bool value) => themePreferenceService.IsDarkMode = value;

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        LoadError = string.Empty;
        try
        {
            var errors = new List<string>();
            var account = await mediator.Send(new GetLoggedInAccountQuery());
            if (account.IsSuccess) Email = account.Value!.Email;
            else errors.Add(account.Error?.Message ?? "Nie udało się pobrać danych konta.");

            var profile = await mediator.Send(new GetLoggedInUserProfileQuery());
            if (profile.IsSuccess) Username = profile.Value!.Username;
            else errors.Add(profile.Error?.Message ?? "Nie udało się pobrać profilu.");

            var person = await mediator.Send(new GetLoggedInPersonQuery());
            if (person.IsSuccess)
            {
                FirstName = person.Value!.FirstName;
                LastName = person.Value.LastName;
                DateOfBirth = person.Value.DateOfBirth.ToString("dd.MM.yyyy");
            }
            else errors.Add(person.Error?.Message ?? "Nie udało się pobrać danych osoby.");

            var preferences = await mediator.Send(new GetLoggedInPreferencesQuery());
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
        if (section == "profile")
        {
            await popupService.ShowAsync<SettingsProfileViewModel, string, Nothing>(Username);
            return;
        }
        Section = section;
        Title = section switch { "account" => "Konto", "language" => "Język", _ => "Ustawienia" };
    }

    [RelayCommand]
    private void ShowUnavailable(string action)
    {
        // Figma adaptation: Identity API exposes neither change-email + code confirmation
        // nor password-reset endpoints. Show the limitation before collecting personal data;
        // never render a working-looking form whose submission cannot be persisted.
        Title = action == "email" ? "Zmień adres email" : "Zmień hasło";
        UnavailableMessage = action == "email"
            ? "Zmiana adresu email nie jest obecnie dostępna. Możesz nadal logować się dotychczasowym adresem."
            : "Zmiana hasła nie jest obecnie dostępna w aplikacji.";
        Section = "unavailable";
    }

    [RelayCommand]
    private async Task BackAsync()
    {
        if (IsOverview) await navigationService.GoBackAsync();
        else if (IsUnavailable) await OpenSectionAsync("account");
        else await OpenSectionAsync("overview");
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        if (!await popupService.ShowConfirmAsync("Wylogować się?", "Możesz ponownie zalogować się do swojego konta.", "Wyloguj", "Anuluj")) return;
        try
        {
            var result = await mediator.Send(new LogoutCommand());
            if (!result.IsSuccess)
            {
                await popupService.ShowErrorAsync("Nie udało się wylogować", result.Error?.Message ?? "Spróbuj ponownie.");
                return;
            }
            await shellService.SwitchToAuthShellAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await popupService.ShowErrorAsync("Nie udało się wylogować", "Spróbuj ponownie za chwilę.");
        }
    }
}

