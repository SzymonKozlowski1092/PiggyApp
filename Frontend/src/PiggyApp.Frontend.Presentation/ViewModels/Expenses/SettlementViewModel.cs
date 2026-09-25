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
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Expenses;

public partial class SettlementViewModel(
    IMediator mediator, ISecureStorageService secureStorage,
    INavigationService navigationService, IPopupService popupService)
    : ObservableObject, IParameterReceiver<ThreadNavigationParameter>
{
    private ThreadNavigationParameter? _thread;
    private Guid _recordedByMemberId;
    private Guid? _historyCursor;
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

    public async Task Initialize(ThreadNavigationParameter parameter)
    {
        _thread = parameter;
        ThreadName = parameter.Name;
        IsLoading = true;
        ErrorMessage = string.Empty;
        try
        {
            var result = await mediator.Send(new GetThreadDetailsQuery(parameter.ThreadId));
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error?.Message ?? "Nie udało się pobrać uczestników.";
                return;
            }
            var thread = result.Value!;
            CurrencyCode = thread.CurrencyCode;
            Members.Clear();
            foreach (var member in thread.Members)
                Members.Add(new(member.Id, member.DisplayName));
            var userId = await secureStorage.GetUserIdAsync();
            var myMember = userId.HasValue
                ? thread.Members.FirstOrDefault(member => member.ProfileId == userId.Value)
                : null;
            _recordedByMemberId = myMember?.Id ?? Guid.Empty;
            FromMember = Members.FirstOrDefault(member => member.Id == _recordedByMemberId);
            ToMember = Members.FirstOrDefault(member => member.Id != _recordedByMemberId);
            CanSave = _recordedByMemberId != Guid.Empty && Members.Count > 1;
            if (!CanSave) ErrorMessage = "Spłatę można odnotować, gdy w rachunku są co najmniej dwie osoby.";
            await LoadHistoryAsync(true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = "Nie udało się przygotować spłaty. Spróbuj ponownie.";
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private async Task LoadMoreHistoryAsync()
    {
        if (IsLoading || !CanLoadMoreHistory) return;
        IsLoading = true;
        try { await LoadHistoryAsync(false); }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = "Nie udało się pobrać historii spłat.";
        }
        finally { IsLoading = false; }
    }

    private async Task LoadHistoryAsync(bool reset)
    {
        if (_thread is null) return;
        var result = await mediator.Send(new GetSettlementsQuery(_thread.ThreadId, reset ? null : _historyCursor, PageSize));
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
        if (_thread is null || IsLoading || !CanSave) return;
        ErrorMessage = string.Empty;
        if (FromMember is null || ToMember is null || FromMember.Id == ToMember.Id)
        {
            ErrorMessage = "Wybierz różne osoby jako wpłacającego i odbiorcę.";
            return;
        }
        if (!ExpenseAmount.TryParse(Amount, out var amount) || amount <= 0 || amount > 999_999_999_999_999.9999m || decimal.Round(amount, 4) != amount)
        {
            ErrorMessage = "Podaj dodatnią kwotę (maksymalnie 4 miejsca po przecinku).";
            return;
        }
        // ADAPTACJA FIGMY: API zapisuje fakt spłaty, nie wykonuje przelewu.
        // Wybór nadawcy/odbiorcy jest jawny, bo publiczny kontrakt wymaga obu membership IDs.
        if (!await popupService.ShowConfirmAsync("Odnotuj spłatę",
            $"{FromMember.Name} → {ToMember.Name}: {ExpenseAmount.Format(amount, CurrencyCode)}. Potwierdzasz, że pieniądze zostały już przekazane?",
            "Zapisz"))
            return;
        IsLoading = true;
        try
        {
            var result = await mediator.Send(new CreateSettlementCommand(_thread.ThreadId,
                new CreateSettlementRequestDto(FromMember.Id, ToMember.Id, _recordedByMemberId, amount)));
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error?.Message ?? "Nie udało się odnotować spłaty.";
                return;
            }
            Amount = string.Empty;
            await popupService.ShowInfoAsync("Spłata zapisana", "Odnotowano przekazaną kwotę. Saldo rachunku zostanie odświeżone.");
            await navigationService.GoBackAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = "Nie udało się odnotować spłaty. Sprawdź historię przed ponowieniem.";
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private Task CloseAsync() => IsLoading ? Task.CompletedTask : navigationService.GoBackAsync();
}
