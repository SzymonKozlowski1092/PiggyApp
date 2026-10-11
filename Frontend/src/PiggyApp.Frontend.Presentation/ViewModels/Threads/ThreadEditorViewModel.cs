using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Threads.Commands.CreateInviteCode;
using PiggyApp.Frontend.Application.Threads.Commands.CreateThread;
using PiggyApp.Frontend.Application.Threads.Commands.UseInviteCode;
using PiggyApp.Frontend.Application.Threads.Queries.GetInviteCode;
using PiggyApp.Frontend.Application.UserProfile.Currencies.Queries;
using PiggyApp.Frontend.Contracts.UserProfile.Currency.Responses;
using PiggyApp.Frontend.Core.Constants.Threads;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Threads;

public partial class ThreadEditorViewModel(
    IMediator mediator,
    INavigationService navigationService,
    IPopupService popupService,
    IPopupController<ThreadEditorResult>? popupController = null)
    : ObservableObject, IParameterReceiver<ThreadEditorNavigationParameter>
{
    private ThreadTypeFilter _threadType;
    [ObservableProperty] public partial string PageTitle { get; set; } = "Nowy rachunek";
    [ObservableProperty] public partial string NameLabel { get; set; } = "Nazwa rachunku";
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string CurrencyCode { get; set; } = "PLN";
    [ObservableProperty] public partial string InviteCode { get; set; } = string.Empty;
    [ObservableProperty] public partial string GeneratedCode { get; set; } = string.Empty;
    [ObservableProperty] public partial bool HasGeneratedCode { get; set; }
    [ObservableProperty] public partial bool IsContact { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFormEnabled))]
    public partial bool IsBusy { get; set; }
    [ObservableProperty] public partial bool ShowChoice { get; set; } = true;
    [ObservableProperty] public partial bool ShowCreate { get; set; }
    [ObservableProperty] public partial bool ShowJoin { get; set; }
    [ObservableProperty] public partial bool ShowInvite { get; set; }
    [ObservableProperty] public partial ObservableCollection<CurrencyCatalogResponseDto> Currencies { get; set; } = new();
    [ObservableProperty] public partial CurrencyCatalogResponseDto? SelectedCurrency { get; set; }
    [ObservableProperty] public partial bool HasCurrencies { get; set; }
    [ObservableProperty] public partial bool HasNoCurrencies { get; set; } = true;
    [ObservableProperty] public partial string CurrencyError { get; set; } = string.Empty;
    public string CreateLabel => IsContact ? "Dodaj kontakt bez konta" : "Stwórz nowy rachunek";
    public string JoinLabel => IsContact ? "Wpisz kod kontaktu" : "Dołącz do rachunku";
    public string Intro => IsContact ? "Dodaj osobę do wspólnych rozliczeń" : "Rozliczaj wspólne wydatki w grupie";
    public bool IsGroup => !IsContact;
    public bool IsFormEnabled => !IsBusy;
    public string ThreadImage => IsContact ? "figma_avatar.png" : "figma_thread.png";
    public string DialogTitle => ShowCreate ? IsContact ? "Dodaj kontakt" : "Utwórz rachunek"
        : ShowJoin ? IsContact ? "Wpisz kod" : "Dołącz do rachunku"
        : ShowInvite ? "Kod dla znajomego" : PageTitle;
    public string BackToChoiceText => IsContact ? "Wróć do kontaktów" : "Wróć do wyboru";

    public Task Initialize(ThreadTypeFilter parameter) => Initialize(new ThreadEditorNavigationParameter(parameter));

    public async Task Initialize(ThreadEditorNavigationParameter parameter)
    {
        _threadType = parameter.ThreadType;
        IsContact = parameter.ThreadType == ThreadTypeFilter.Contact;
        PageTitle = IsContact ? "Nowy kontakt" : "Nowy rachunek";
        NameLabel = IsContact ? "Nazwa kontaktu" : "Nazwa rachunku";
        OnPropertyChanged(nameof(CreateLabel)); OnPropertyChanged(nameof(JoinLabel)); OnPropertyChanged(nameof(Intro));
        OnPropertyChanged(nameof(IsGroup));
        OnPropertyChanged(nameof(ThreadImage));
        OnPropertyChanged(nameof(BackToChoiceText));
        var action = IsContact && parameter.Action == ContactCreationAction.Cancel
            ? ContactCreationAction.EnterCode
            : parameter.Action;
        SetMode(
            create: action == ContactCreationAction.CreatePlaceholder,
            join: action == ContactCreationAction.EnterCode,
            invite: action == ContactCreationAction.GenerateCode);
        try
        {
            var result = await mediator.Send(new GetCurrenciesQuery());
            if (result.IsSuccess)
            {
                Currencies = new(result.Value!);
                HasCurrencies = Currencies.Count > 0;
                HasNoCurrencies = !HasCurrencies;
                SelectedCurrency = Currencies.FirstOrDefault(currency => currency.Code == CurrencyCode) ?? Currencies.FirstOrDefault();
            }
            else CurrencyError = "Nie udało się pobrać listy walut. Wpisz kod waluty ręcznie.";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            CurrencyError = "Nie udało się pobrać listy walut. Wpisz kod waluty ręcznie.";
        }
    }

    partial void OnSelectedCurrencyChanged(CurrencyCatalogResponseDto? value)
    {
        if (value is not null) CurrencyCode = value.Code;
    }

    [RelayCommand] private void ChooseCreate() => SetMode(create: true);
    [RelayCommand] private void ChooseJoin() => SetMode(join: true);
    [RelayCommand] private void ChooseInvite() => SetMode(invite: true);
    [RelayCommand]
    private async Task ChooseActionAsync()
    {
        if (IsContact)
        {
            await GoBackAsync();
            return;
        }
        SetMode();
    }
    private void SetMode(bool create = false, bool join = false, bool invite = false)
    {
        ShowCreate = create; ShowJoin = join; ShowInvite = invite; ShowChoice = !create && !join && !invite;
        OnPropertyChanged(nameof(DialogTitle));
    }

    [RelayCommand]
    private async Task CreateAsync()
    {
        if (IsBusy) return;
        var name = Name.Trim();
        var maxLength = IsContact ? 80 : 100;
        if (name.Length < 2 || name.Length > maxLength || name.Any(char.IsControl))
        {
            await popupService.ShowErrorAsync("Sprawdź nazwę", $"Nazwa musi mieć od 2 do {maxLength} znaków.");
            return;
        }
        if (!await ValidateCurrencyAsync()) return;
        IsBusy = true;
        try
        {
            var result = await mediator.Send(new CreateThreadCommand(name, CurrencyCode, _threadType));
            if (!result.IsSuccess)
            {
                await popupService.ShowErrorAsync("Nie udało się zapisać", result.Error?.Message ?? "Spróbuj ponownie.");
                return;
            }
            // Placeholder contacts use the only public direct-create endpoint. Real users
            // are connected through invitation codes; no unsupported profile lookup is invented.
            var thread = result.Value!;
            var resultParameter = new ThreadNavigationParameter(thread.Id, thread.Name, IsContact);
            if (popupController is not null)
                await popupController.CloseAsync(new(resultParameter));
            else
            {
                await navigationService.GoBackAsync();
                await navigationService.GoToAsync<ThreadDetailsViewModel, ThreadNavigationParameter>(resultParameter);
            }
        }
        catch (Exception ex) { await ShowUnexpectedErrorAsync(ex); }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task JoinAsync()
    {
        if (IsBusy) return;
        var code = InviteCode.Trim().ToUpperInvariant();
        // Backend invitation codes are eight characters, unlike the six-digit email code.
        if (code.Length != 8 || code.Any(c => !"ABCDEFGHJKLMNPQRSTUVWXYZ23456789".Contains(c)))
        {
            await popupService.ShowErrorAsync("Sprawdź kod", "Wpisz 8-znakowy kod zaproszenia.");
            return;
        }
        IsBusy = true;
        try
        {
            var result = await mediator.Send(new UseInviteCodeCommand(code));
            if (!result.IsSuccess) { await popupService.ShowErrorAsync("Nie udało się dołączyć", result.Error?.Message ?? "Sprawdź kod."); return; }
            // POST /invite-codes/{code}/use returns 204, without the resulting thread ID.
            // Return to the refreshed list instead of guessing which thread was created.
            if (popupController is not null)
                await popupController.CloseAsync(new(Joined: true));
            else
            {
                await popupService.ShowInfoAsync("Zaproszenie przyjęte", "Rachunek lub kontakt znajdziesz na swojej liście.");
                await navigationService.GoBackAsync();
            }
        }
        catch (Exception ex) { await ShowUnexpectedErrorAsync(ex); }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task GenerateCodeAsync()
    {
        if (IsBusy || !IsContact || !await ValidateCurrencyAsync()) return;
        IsBusy = true;
        try
        {
            var result = await mediator.Send(new CreateInviteCodeCommand(ThreadTypeFilter.Contact, null, CurrencyCode));
            if (!result.IsSuccess) { await popupService.ShowErrorAsync("Zaproszenie", result.Error?.Message ?? "Nie udało się wygenerować kodu."); return; }
            GeneratedCode = result.Value!.Code;
            HasGeneratedCode = true;
        }
        catch (Exception ex) { await ShowUnexpectedErrorAsync(ex); }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task GetActiveCodeAsync()
    {
        if (IsBusy || !IsContact) return;
        IsBusy = true;
        try
        {
            var result = await mediator.Send(new GetInviteCodeQuery(null));
            if (!result.IsSuccess) { await popupService.ShowInfoAsync("Zaproszenie", result.Error?.Code == 404 ? "Nie masz aktywnego kodu. Możesz wygenerować nowy." : result.Error?.Message ?? "Nie udało się pobrać kodu."); return; }
            GeneratedCode = result.Value!.Code;
            CurrencyCode = result.Value.CurrencyCode ?? CurrencyCode;
            SelectedCurrency = Currencies.FirstOrDefault(currency => currency.Code == CurrencyCode);
            HasGeneratedCode = true;
        }
        catch (Exception ex) { await ShowUnexpectedErrorAsync(ex); }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private Task GoBackAsync() => IsBusy ? Task.CompletedTask
        : popupController is not null ? popupController.CloseAsync(null) : navigationService.GoBackAsync();
    private async Task<bool> ValidateCurrencyAsync()
    {
        CurrencyCode = CurrencyCode.Trim().ToUpperInvariant();
        if (CurrencyCode.Length == 3 && CurrencyCode.All(c => c is >= 'A' and <= 'Z')) return true;
        await popupService.ShowErrorAsync("Sprawdź walutę", "Wpisz trzy litery kodu waluty, np. PLN, EUR lub USD.");
        return false;
    }
    private Task ShowUnexpectedErrorAsync(Exception ex)
    {
        System.Diagnostics.Debug.WriteLine(ex);
        return popupService.ShowErrorAsync("Nie udało się wykonać operacji", "Spróbuj ponownie za chwilę.");
    }
}
