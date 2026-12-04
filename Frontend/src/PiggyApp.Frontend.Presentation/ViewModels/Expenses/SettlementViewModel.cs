using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Expenses.Commands;
using PiggyApp.Frontend.Application.Expenses.Queries;
using PiggyApp.Frontend.Application.Threads.Queries.GetThreadDetails;
using PiggyApp.Frontend.Contracts.Expenses.Requests;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Expenses;

public partial class SettlementViewModel(
    IMediator mediator, ISecureStorageService secureStorage,
    INavigationService navigationService, IPopupService popupService)
    : ObservableObject, IParameterReceiver<SettlementNavigationParameter>
{
    private SettlementNavigationParameter? _parameter;
    private Guid _recordedByMemberId;
    private Guid? _historyCursor;
    private int _initializationVersion;
    private const int PageSize = 20;
    public ObservableCollection<ExpenseMemberViewModel> Members { get; } = [];
    public ObservableCollection<SettlementListItemViewModel> History { get; } = [];

    [ObservableProperty] public partial string ThreadName { get; set; } = string.Empty;
    [ObservableProperty] public partial string CurrencyCode { get; set; } = string.Empty;
    [ObservableProperty] public partial string Amount { get; set; } = string.Empty;
    [ObservableProperty] public partial ExpenseMemberViewModel? FromMember { get; set; }
    [ObservableProperty] public partial ExpenseMemberViewModel? ToMember { get; set; }
    [ObservableProperty] public partial string ErrorMessage { get; set; } = string.Empty;
    [ObservableProperty] public partial bool IsLoading { get; set; }
    [ObservableProperty] public partial bool CanSave { get; set; }
    [ObservableProperty] public partial bool CanLoadMoreHistory { get; set; }
    [ObservableProperty] public partial bool HasHistory { get; set; }

    public async Task Initialize(SettlementNavigationParameter parameter)
    {
        // Shell can deliver the same parameters again when a confirmation popup closes.
        if (_parameter is { } current && current.Thread.ThreadId == parameter.Thread.ThreadId &&
            current.Prefill == parameter.Prefill && (CanSave || IsLoading)) return;

        var initializationVersion = ++_initializationVersion;
        _parameter = parameter;
        _recordedByMemberId = Guid.Empty;
        _historyCursor = null;
        ThreadName = parameter.Thread.Name;
        CurrencyCode = string.Empty;
        Amount = string.Empty;
        FromMember = null;
        ToMember = null;
        CanSave = false;
        CanLoadMoreHistory = false;
        HasHistory = false;
        Members.Clear();
        History.Clear();
        IsLoading = true;
        ErrorMessage = string.Empty;
        try
        {
            var result = await mediator.Send(new GetThreadDetailsQuery(parameter.Thread.ThreadId));
            if (initializationVersion != _initializationVersion) return;
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error?.Message ?? "Nie udało się pobrać uczestników.";
                return;
            }
            var thread = result.Value!;
            if (thread.Id != parameter.Thread.ThreadId)
            {
                ErrorMessage = "Pobrane dane dotyczą innego rachunku. Otwórz spłatę ponownie.";
                return;
            }
            ThreadName = thread.Name;
            CurrencyCode = thread.CurrencyCode;
            foreach (var member in thread.Members)
                Members.Add(new(member.Id, member.DisplayName));
            var userId = await secureStorage.GetUserIdAsync();
            if (initializationVersion != _initializationVersion) return;
            var myMember = userId.HasValue && userId.Value != Guid.Empty
                ? thread.Members.FirstOrDefault(member => member.ProfileId == userId.Value)
                : null;
            _recordedByMemberId = myMember?.Id ?? Guid.Empty;

            if (parameter.Prefill is { } prefill)
            {
                if (prefill.FromThreadMemberId == Guid.Empty || prefill.ToThreadMemberId == Guid.Empty ||
                    prefill.FromThreadMemberId == prefill.ToThreadMemberId || prefill.Amount <= 0 ||
                    !string.Equals(prefill.CurrencyCode, CurrencyCode, StringComparison.OrdinalIgnoreCase))
                {
                    ErrorMessage = "Dane wybranego przelewu są nieprawidłowe lub waluta rachunku uległa zmianie. Odśwież plan rozliczenia.";
                    return;
                }
                FromMember = Members.FirstOrDefault(member => member.Id == prefill.FromThreadMemberId);
                ToMember = Members.FirstOrDefault(member => member.Id == prefill.ToThreadMemberId);
                Amount = prefill.Amount.ToString("0.############################", CultureInfo.InvariantCulture);
                if (FromMember is null || ToMember is null)
                {
                    ErrorMessage = "Nie można odnaleźć uczestników wybranego przelewu w tym rachunku. Odśwież plan rozliczenia.";
                    return;
                }
            }
            else
            {
                FromMember = Members.FirstOrDefault(member => member.Id == _recordedByMemberId);
                ToMember = Members.FirstOrDefault(member => member.Id != _recordedByMemberId);
            }

            CanSave = _recordedByMemberId != Guid.Empty && Members.Count > 1;
            if (!CanSave)
            {
                ErrorMessage = _recordedByMemberId == Guid.Empty
                    ? "Nie można potwierdzić Twojego członkostwa w tym rachunku. Otwórz spłatę ponownie."
                    : "Spłatę można odnotować, gdy w rachunku są co najmniej dwie osoby.";
                return;
            }
            await LoadHistoryAsync(true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            if (initializationVersion != _initializationVersion) return;
            CanSave = false;
            _recordedByMemberId = Guid.Empty;
            ErrorMessage = "Nie udało się przygotować spłaty. Spróbuj ponownie.";
        }
        finally
        {
            if (initializationVersion == _initializationVersion) IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task LoadMoreHistoryAsync()
    {
        if (IsLoading || !CanLoadMoreHistory) return;
        var initializationVersion = _initializationVersion;
        IsLoading = true;
        try { await LoadHistoryAsync(false); }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            if (initializationVersion != _initializationVersion) return;
            ErrorMessage = "Nie udało się pobrać historii spłat.";
        }
        finally
        {
            if (initializationVersion == _initializationVersion) IsLoading = false;
        }
    }

    private async Task LoadHistoryAsync(bool reset)
    {
        if (_parameter is null) return;
        var initializationVersion = _initializationVersion;
        var result = await mediator.Send(new GetSettlementsQuery(_parameter.Thread.ThreadId, reset ? null : _historyCursor, PageSize));
        if (initializationVersion != _initializationVersion) return;
        if (!result.IsSuccess)
        {
            ErrorMessage = result.Error?.Message ?? "Nie udało się pobrać historii spłat.";
            return;
        }
        if (reset) History.Clear();
        foreach (var settlement in result.Value!)
        {
            var from = Members.FirstOrDefault(member => member.Id == settlement.FromThreadMemberId)?.Name ?? "Uczestnik";
            var to = Members.FirstOrDefault(member => member.Id == settlement.ToThreadMemberId)?.Name ?? "Uczestnik";
            History.Add(new($"{from} → {to}", ExpenseAmount.Format(settlement.Amount, settlement.CurrencyCode),
                settlement.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm", CultureInfo.CurrentCulture)));
        }
        _historyCursor = result.Value.LastOrDefault()?.Id;
        CanLoadMoreHistory = result.Value.Count == PageSize;
        HasHistory = History.Count > 0;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (_parameter is null || IsLoading || !CanSave) return;
        ErrorMessage = string.Empty;
        var fromMember = FromMember;
        var toMember = ToMember;
        if (fromMember is null || toMember is null || fromMember.Id == toMember.Id)
        {
            ErrorMessage = "Wybierz różne osoby jako wpłacającego i odbiorcę.";
            return;
        }
        if (!ExpenseAmount.TryParse(Amount, out var amount) || amount <= 0 || amount > 999_999_999_999_999.9999m || decimal.Round(amount, 4) != amount)
        {
            ErrorMessage = "Podaj dodatnią kwotę (maksymalnie 4 miejsca po przecinku).";
            return;
        }
        var initializationVersion = _initializationVersion;
        var command = new CreateSettlementCommand(_parameter.Thread.ThreadId,
            new CreateSettlementRequestDto(fromMember.Id, toMember.Id, _recordedByMemberId, amount));
        if (!await popupService.ShowConfirmAsync("Odnotuj spłatę",
            $"{fromMember.Name} → {toMember.Name}: {ExpenseAmount.Format(amount, CurrencyCode)}. Potwierdzasz, że pieniądze zostały już przekazane?",
            "Zapisz") || initializationVersion != _initializationVersion)
            return;
        IsLoading = true;
        try
        {
            var result = await mediator.Send(command);
            if (initializationVersion != _initializationVersion) return;
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error?.Message ?? "Nie udało się odnotować spłaty.";
                return;
            }
            Amount = string.Empty;
            await popupService.ShowInfoAsync("Spłata zapisana", "Odnotowano przekazaną kwotę. Saldo rachunku zostanie odświeżone.");
            if (initializationVersion == _initializationVersion) await navigationService.GoBackAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            if (initializationVersion != _initializationVersion) return;
            ErrorMessage = "Nie udało się odnotować spłaty. Sprawdź historię przed ponowieniem.";
        }
        finally
        {
            if (initializationVersion == _initializationVersion) IsLoading = false;
        }
    }

    [RelayCommand]
    private Task CloseAsync() => IsLoading ? Task.CompletedTask : navigationService.GoBackAsync();
}
