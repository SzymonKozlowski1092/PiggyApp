using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.UserProfile.Account.Commands.CreateUserPreferences;
using PiggyApp.Frontend.Application.UserProfile.Account.Queries;
using PiggyApp.Frontend.Application.UserProfile.Currencies.Queries;
using PiggyApp.Frontend.Application.UserProfile.Persons.Commands.CreatePerson;
using PiggyApp.Frontend.Application.UserProfile.Persons.Queries.GetLoggedInPersonQuery;
using PiggyApp.Frontend.Application.UserProfile.Profile.Queries;
using PiggyApp.Frontend.Contracts.UserProfile.Currency.Responses;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.MainApp;

namespace PiggyApp.Frontend.Presentation.ViewModels.UserProfile.Create
{
    public partial class CreatePersonViewModel(
        IMediator mediator,
        INavigationService navigationService,
        IPopupService popupService) : ObservableObject
    {
        [ObservableProperty] public partial string FirstName { get; set; } = string.Empty;
        [ObservableProperty] public partial string LastName { get; set; } = string.Empty;
        [ObservableProperty] public partial DateTime DateOfBirth { get; set; } = new(2000, 1, 1);
        [ObservableProperty] public partial CurrencyCatalogResponseDto? SelectedCurrency { get; set; }
        [ObservableProperty] public partial string SavedCurrencyCode { get; set; } = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanEditPersonalData))]
        public partial bool IsPersonSaved { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanSelectCurrency), nameof(NeedsPreferences))]
        public partial bool HasPreferences { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanEditPersonalData), nameof(CanSelectCurrency))]
        [NotifyCanExecuteChangedFor(nameof(CreateCommand))]
        public partial bool IsLoading { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasLoadError))]
        [NotifyCanExecuteChangedFor(nameof(CreateCommand))]
        public partial string LoadError { get; set; } = string.Empty;

        public ObservableCollection<CurrencyCatalogResponseDto> Currencies { get; } = [];
        public DateTime MaxDateOfBirth => DateTime.Today;
        public bool CanEditPersonalData => !IsPersonSaved && !IsLoading;
        public bool CanSelectCurrency => !HasPreferences && !IsLoading;
        public bool NeedsPreferences => !HasPreferences;
        public bool HasLoadError => !string.IsNullOrWhiteSpace(LoadError);
        private bool CanCreate() => !IsLoading && !HasLoadError;

        [RelayCommand]
        private async Task LoadAsync()
        {
            if (IsLoading) return;
            IsLoading = true;
            LoadError = string.Empty;
            try
            {
                if (!await ReadProgressAsync()) return;
                // Existing preferences are immutable in this API; no catalog is needed to retain them.
                if (HasPreferences) return;
                var result = await mediator.Send(new GetCurrenciesQuery());
                if (!result.IsSuccess)
                {
                    LoadError = result.Error?.Message ?? "Nie udało się pobrać walut.";
                    return;
                }
                var previousCode = SelectedCurrency?.Code;
                Currencies.Clear();
                foreach (var currency in result.Value!) Currencies.Add(currency);
                SelectedCurrency = Currencies.FirstOrDefault(x => x.Code == previousCode)
                    ?? Currencies.FirstOrDefault(x => x.Code == "PLN")
                    ?? Currencies.FirstOrDefault();
                if (SelectedCurrency is null) LoadError = "Brak dostępnych walut. Spróbuj ponownie za chwilę.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                LoadError = "Nie udało się pobrać danych rejestracji. Spróbuj ponownie.";
            }
            finally { IsLoading = false; }
        }

        private async Task<bool> ReadProgressAsync()
        {
            var person = await mediator.Send(new GetLoggedInPersonQuery());
            if (person.IsSuccess)
            {
                IsPersonSaved = true;
                FirstName = person.Value!.FirstName;
                LastName = person.Value.LastName;
                DateOfBirth = person.Value.DateOfBirth.ToDateTime(TimeOnly.MinValue);
            }
            else if (person.Error?.Code == 404) IsPersonSaved = false;
            else
            {
                LoadError = person.Error?.Message ?? "Nie udało się sprawdzić danych osoby.";
                return false;
            }

            var preferences = await mediator.Send(new GetLoggedInPreferencesQuery());
            if (preferences.IsSuccess)
            {
                HasPreferences = true;
                SavedCurrencyCode = preferences.Value!.CurrencyPreview.Code;
            }
            else if (preferences.Error?.Code == 404)
            {
                HasPreferences = false;
                SavedCurrencyCode = string.Empty;
            }
            else
            {
                LoadError = preferences.Error?.Message ?? "Nie udało się sprawdzić preferencji.";
                return false;
            }
            return true;
        }

        [RelayCommand(CanExecute = nameof(CanCreate))]
        private async Task CreateAsync()
        {
            if (IsLoading) return;
            IsLoading = true;
            try
            {
                LoadError = string.Empty;
                // Both writes have independent lifetimes. Recheck saved state before every retry
                // to avoid re-creating person data after only preferences creation failed.
                if (!await ReadProgressAsync())
                {
                    await popupService.ShowErrorAsync("Nie udało się sprawdzić danych", LoadError);
                    return;
                }
                if (!IsPersonSaved && (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName)))
                {
                    await popupService.ShowErrorAsync("Błędy w formularzu", "Imię i nazwisko muszą być uzupełnione.");
                    return;
                }
                if (!IsPersonSaved && (FirstName.Trim().Length > 50 || LastName.Trim().Length > 50))
                {
                    await popupService.ShowErrorAsync("Błędy w formularzu", "Imię i nazwisko mogą mieć maksymalnie po 50 znaków.");
                    return;
                }
                if (!IsPersonSaved && DateOfBirth.Date > DateTime.Today)
                {
                    await popupService.ShowErrorAsync("Błędy w formularzu", "Data urodzenia nie może być w przyszłości.");
                    return;
                }
                if (!HasPreferences && (SelectedCurrency is null || !Currencies.Contains(SelectedCurrency)))
                {
                    await popupService.ShowErrorAsync("Wybierz walutę", "Wybierz walutę z listy dostępnej dla konta.");
                    return;
                }

                if (!IsPersonSaved)
                {
                    var person = await mediator.Send(new CreatePersonCommand(FirstName.Trim(), LastName.Trim(), DateOnly.FromDateTime(DateOfBirth)));
                    if (!person.IsSuccess)
                    {
                        await popupService.ShowErrorAsync("Nie udało się zapisać danych", person.Error?.Message ?? "Spróbuj ponownie.");
                        return;
                    }
                    IsPersonSaved = true;
                }
                if (!HasPreferences)
                {
                    var preferences = await mediator.Send(new CreateUserPreferencesCommand(SelectedCurrency!.Code));
                    if (!preferences.IsSuccess)
                    {
                        await popupService.ShowErrorAsync("Nie udało się zapisać waluty",
                            "Dane osobowe zostały zapisane. " + (preferences.Error?.Message ?? "Spróbuj ponownie, aby dokończyć ten krok."));
                        return;
                    }
                    HasPreferences = true;
                    SavedCurrencyCode = preferences.Value!.CurrencyPreview.Code;
                }

                var profile = await mediator.Send(new GetLoggedInUserProfileQuery());
                if (profile.IsSuccess) await navigationService.GoToAndClearStackAsync<HomeViewModel>();
                else if (profile.Error?.Code == 404) await navigationService.GoToAndClearStackAsync<CreateProfileViewModel>();
                else await popupService.ShowErrorAsync("Nie udało się sprawdzić profilu",
                    profile.Error?.Message ?? "Dane zostały zapisane. Spróbuj ponownie.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                await popupService.ShowErrorAsync("Nie udało się zapisać danych", "Spróbuj ponownie za chwilę. Zapisane dane zostaną zachowane.");
            }
            finally { IsLoading = false; }
        }
    }
}
