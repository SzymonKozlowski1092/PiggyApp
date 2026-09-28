using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Expenses.Queries;
using PiggyApp.Frontend.Application.Expenses.Settlements;
using PiggyApp.Frontend.Application.Threads.Queries.GetThreadDetails;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses.Parameters;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Expenses;

public partial class GroupSettlementPlanViewModel(
    IMediator mediator, ISecureStorageService secureStorage, INavigationService navigationService)
    : ObservableObject, IParameterReceiver<ThreadNavigationParameter>
{
    private ThreadNavigationParameter? _thread;
    private CancellationTokenSource? _calculation;
    private string _currencyCode = string.Empty;

    public ObservableCollection<SettlementTransferViewModel> OutgoingTransfers { get; } = [];
    public ObservableCollection<SettlementTransferViewModel> IncomingTransfers { get; } = [];

    [ObservableProperty] public partial string ThreadName { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanRefresh))]
    [NotifyCanExecuteChangedFor(nameof(RefreshCommand))]
    [NotifyCanExecuteChangedFor(nameof(RecordSettlementCommand))]
    public partial bool IsLoading { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RecordSettlementCommand))]
    public partial bool HasPlan { get; set; }
    [ObservableProperty] public partial bool HasOutgoingTransfers { get; set; }
    [ObservableProperty] public partial bool HasIncomingTransfers { get; set; }
    [ObservableProperty] public partial string StatusText { get; set; } = string.Empty;
    [ObservableProperty] public partial string ErrorMessage { get; set; } = string.Empty;

    public bool CanRefresh => _thread is { IsContact: false } && !IsLoading;

    public Task Initialize(ThreadNavigationParameter parameter)
    {
        CancelCalculation();
        _thread = parameter;
        ThreadName = parameter.Name;
        ClearPlan();
        ErrorMessage = string.Empty;
        OnPropertyChanged(nameof(CanRefresh));
        RefreshCommand.NotifyCanExecuteChanged();
        if (parameter.IsContact)
        {
            ErrorMessage = "Plan przelewów jest dostępny dla grup.";
            return Task.CompletedTask;
        }
        return RefreshAsync();
    }

    [RelayCommand(CanExecute = nameof(CanRefresh))]
    public async Task RefreshAsync()
    {
        if (_thread is not { IsContact: false } thread) return;
        CancelCalculation();
        var calculation = new CancellationTokenSource();
        _calculation = calculation;
        IsLoading = true;
        ClearPlan();
        ErrorMessage = string.Empty;
        try
        {
            var userId = await secureStorage.GetUserIdAsync();
            if (_calculation != calculation) return;
            if (!userId.HasValue || userId.Value == Guid.Empty)
            {
                ErrorMessage = "Nie udało się rozpoznać zalogowanego użytkownika. Zaloguj się ponownie.";
                return;
            }

            var detailsTask = mediator.Send(new GetThreadDetailsQuery(thread.ThreadId), calculation.Token);
            var balancesTask = mediator.Send(new GetThreadBalancesQuery(thread.ThreadId), calculation.Token);
            await Task.WhenAll(detailsTask, balancesTask);
            if (_calculation != calculation) return;
            var details = await detailsTask;
            var balances = await balancesTask;
            if (!details.IsSuccess || details.Value is null)
            {
                ErrorMessage = details.Error?.Message ?? "Nie udało się pobrać grupy. Spróbuj ponownie.";
                return;
            }
            if (!balances.IsSuccess || balances.Value is null)
            {
                ErrorMessage = balances.Error?.Message ?? "Nie udało się pobrać sald. Spróbuj ponownie.";
                return;
            }

            var snapshot = balances.Value;
            if (details.Value.Id != thread.ThreadId || snapshot.ThreadId != thread.ThreadId ||
                !string.Equals(snapshot.CurrencyCode, details.Value.CurrencyCode, StringComparison.Ordinal))
            {
                ErrorMessage = "Nie udało się dopasować sald do grupy. Odśwież dane.";
                return;
            }
            if (snapshot.Members is null || snapshot.Members.Any(member => member is null))
            {
                ErrorMessage = "Brakuje pełnych danych salda grupy. Odśwież dane.";
                return;
            }
            snapshot = snapshot with { Members = [.. snapshot.Members] };
            var myMemberIds = snapshot.Members
                .Where(member => member.ProfileId == userId.Value)
                .Select(member => member.ThreadMemberId).ToHashSet();
            if (myMemberIds.Count == 0)
            {
                ErrorMessage = "Nie znaleziono Twojego członkostwa w saldach tej grupy. Odśwież dane.";
                return;
            }

            ThreadName = details.Value.Name;
            _thread = thread with { Name = ThreadName };
            // Everyone calculates the same complete plan. Filtering is only a
            // presentation step, so a sender and recipient see the same transfer.
            var result = await Task.Run(() => SettlementPlanCalculator.Calculate(snapshot, calculation.Token), calculation.Token);
            if (_calculation != calculation) return;
            if (result.Status == SettlementPlanStatus.InvalidBalances)
            {
                ErrorMessage = result.Message ?? "Nie udało się wyliczyć planu. Odśwież salda grupy.";
                return;
            }

            var members = snapshot.Members.ToDictionary(member => member.ThreadMemberId);
            var duplicateNames = snapshot.Members
                .Where(member => !string.IsNullOrWhiteSpace(member.DisplayName))
                .GroupBy(member => member.DisplayName!.Trim(), StringComparer.Ordinal)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToHashSet(StringComparer.Ordinal);

            string Name(Guid id)
            {
                var member = members[id];
                var name = member.DisplayName?.Trim();
                if (string.IsNullOrEmpty(name)) name = $"Uczestnik ({id:D})";
                else if (duplicateNames.Contains(name)) name = $"{name} ({id:D})";
                return member.IsActive ? name : $"{name} · były członek";
            }

            foreach (var transfer in result.Transfers)
            {
                var amountText = $"{transfer.Amount.ToString("0.############################", CultureInfo.CurrentCulture)} {snapshot.CurrencyCode}";
                if (myMemberIds.Contains(transfer.FromThreadMemberId))
                    OutgoingTransfers.Add(new(transfer.FromThreadMemberId, transfer.ToThreadMemberId, transfer.Amount,
                        $"Do: {Name(transfer.ToThreadMemberId)}", amountText));
                if (myMemberIds.Contains(transfer.ToThreadMemberId))
                    IncomingTransfers.Add(new(transfer.FromThreadMemberId, transfer.ToThreadMemberId, transfer.Amount,
                        $"Od: {Name(transfer.FromThreadMemberId)}", amountText));
            }

            HasOutgoingTransfers = OutgoingTransfers.Count > 0;
            HasIncomingTransfers = IncomingTransfers.Count > 0;
            StatusText = !HasOutgoingTransfers && !HasIncomingTransfers
                ? "Twoje saldo jest rozliczone. Nie masz przelewów do wysłania ani do otrzymania."
                : result.Status == SettlementPlanStatus.Simplified
                    ? "Plan uproszczony — minimalna liczba przelewów dla całej grupy nie została potwierdzona."
                    : string.Empty;
            _currencyCode = snapshot.CurrencyCode;
            HasPlan = true;
        }
        catch (OperationCanceledException) when (calculation.IsCancellationRequested) { }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            if (_calculation == calculation)
            {
                ClearPlan();
                ErrorMessage = "Nie udało się wyliczyć Twoich przelewów. Spróbuj ponownie.";
            }
        }
        finally
        {
            if (_calculation == calculation)
            {
                _calculation = null;
                IsLoading = false;
            }
            calculation.Dispose();
        }
    }

    public void CancelCalculation()
    {
        var calculation = _calculation;
        _calculation = null;
        calculation?.Cancel();
        IsLoading = false;
    }

    private void ClearPlan()
    {
        _currencyCode = string.Empty;
        OutgoingTransfers.Clear();
        IncomingTransfers.Clear();
        HasPlan = false;
        HasOutgoingTransfers = false;
        HasIncomingTransfers = false;
        StatusText = string.Empty;
    }

    private bool CanRecordSettlement(SettlementTransferViewModel? transfer)
        => _thread is { IsContact: false } && HasPlan && !IsLoading && transfer is not null &&
           (OutgoingTransfers.Contains(transfer) || IncomingTransfers.Contains(transfer));

    [RelayCommand(CanExecute = nameof(CanRecordSettlement))]
    private Task RecordSettlementAsync(SettlementTransferViewModel? transfer)
    {
        if (!CanRecordSettlement(transfer)) return Task.CompletedTask;
        var prefill = new SettlementPrefill(transfer!.FromThreadMemberId, transfer.ToThreadMemberId,
            transfer.Amount, _currencyCode);
        return navigationService.GoToAsync<SettlementViewModel, SettlementNavigationParameter>(new(_thread!, prefill));
    }

    [RelayCommand]
    private void Cancel()
    {
        CancelCalculation();
        ErrorMessage = "Wyliczanie przerwane. Możesz spróbować ponownie.";
    }

    [RelayCommand]
    private Task CloseAsync()
    {
        CancelCalculation();
        return navigationService.GoBackAsync();
    }
}

public sealed record SettlementTransferViewModel(
    Guid FromThreadMemberId, Guid ToThreadMemberId, decimal Amount,
    string Description, string AmountText);
