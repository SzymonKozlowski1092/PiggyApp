using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Expenses.Queries;
using PiggyApp.Frontend.Application.Threads.Queries.GetThreadDetails;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses.Parameters;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Threads;

public partial class ThreadDetailsViewModel(
    IMediator mediator,
    INavigationService navigationService,
    ISecureStorageService secureStorage,
    IPopupService popupService) : ObservableObject, IParameterReceiver<ThreadNavigationParameter>
{
    private ThreadNavigationParameter? _thread;
    private Guid? _latestExpenseId;

    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string ThreadImage { get; set; } = "figma_thread.png";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanOpenSettlementPlan))]
    [NotifyCanExecuteChangedFor(nameof(OpenSettlementPlanCommand))]
    public partial bool IsLoading { get; set; }
    [ObservableProperty] public partial string ErrorMessage { get; set; } = string.Empty;
    [ObservableProperty] public partial bool HasError { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanOpenSettlementPlan))]
    [NotifyCanExecuteChangedFor(nameof(OpenSettlementPlanCommand))]
    public partial bool HasDetails { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsGroup))]
    [NotifyPropertyChangedFor(nameof(BalanceHeading))]
    [NotifyPropertyChangedFor(nameof(ExpensesHeading))]
    [NotifyPropertyChangedFor(nameof(ViewExpensesLabel))]
    [NotifyPropertyChangedFor(nameof(CanOpenSettlementPlan))]
    [NotifyCanExecuteChangedFor(nameof(OpenSettlementPlanCommand))]
    public partial bool IsContact { get; set; }
    public bool IsGroup => !IsContact;
    public bool CanOpenSettlementPlan => IsGroup && HasDetails && !IsLoading;
    public string BalanceHeading => IsContact ? "Saldo" : "Twoje saldo";
    public string ExpensesHeading => IsContact ? "Ostatnie wydatki" : "Ostatni wydatek";
    public string ViewExpensesLabel => IsContact ? "Pokaż wszystkie" : "Wyświetl wydatki";
    public ObservableCollection<RecentExpenseSummaryViewModel> RecentExpenses { get; } = [];
    [ObservableProperty] public partial bool HasRecentExpenses { get; set; }
    [ObservableProperty] public partial ObservableCollection<MemberSummaryViewModel> Members { get; set; } = new();
    [ObservableProperty] public partial string BalanceText { get; set; } = "—";
    [ObservableProperty] public partial string BalanceColor { get; set; } = "#0084FF";
    [ObservableProperty] public partial string LatestExpenseName { get; set; } = "Nie masz jeszcze wydatków";
    [ObservableProperty] public partial string LatestExpenseDescription { get; set; } = string.Empty;
    [ObservableProperty] public partial string BalanceError { get; set; } = string.Empty;

    public Task Initialize(ThreadNavigationParameter parameter)
    {
        if (_thread?.ThreadId == parameter.ThreadId) return Task.CompletedTask;
        _thread = parameter;
        Name = parameter.Name;
        IsContact = parameter.IsContact;
        ThreadImage = parameter.IsContact ? "figma_avatar.png" : "figma_thread.png";
        return RefreshAsync();
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        if (_thread is null || IsLoading) return;
        IsLoading = true;
        HasError = false;
        BalanceError = string.Empty;
        RecentExpenses.Clear();
        HasRecentExpenses = false;
        try
        {
            var detailsTask = mediator.Send(new GetThreadDetailsQuery(_thread.ThreadId));
            var balancesTask = mediator.Send(new GetThreadBalancesQuery(_thread.ThreadId));
            var expensesTask = mediator.Send(new GetExpensesQuery(_thread.ThreadId, null, IsContact ? 3 : 1));
            var userId = await secureStorage.GetUserIdAsync();
            await Task.WhenAll(detailsTask, balancesTask, expensesTask);

            var details = await detailsTask;
            if (!details.IsSuccess)
            {
                ErrorMessage = details.Error?.Message ?? "Nie udało się pobrać rachunku.";
                HasError = true;
                HasDetails = false;
                return;
            }
            Name = details.Value!.Name;
            _thread = _thread with { Name = Name };
            HasDetails = true;
            var balances = await balancesTask;
            Members.Clear();
            foreach (var member in details.Value.Members)
            {
                var balance = balances.IsSuccess
                    ? balances.Value!.Members.FirstOrDefault(value => value.ThreadMemberId == member.Id)
                    : null;
                Members.Add(new MemberSummaryViewModel(member.DisplayName,
                    balance is null ? "—" : $"{balance.Balance:0.####} {balances.Value!.CurrencyCode}",
                    GetBalanceColor(balance?.Balance)));
            }
            var ownBalance = balances.IsSuccess && userId.HasValue
                ? balances.Value!.Members.FirstOrDefault(value => value.ProfileId == userId)
                : null;
            BalanceText = ownBalance is null ? "Saldo niedostępne" : $"{ownBalance.Balance:0.####} {balances.Value!.CurrencyCode}";
            BalanceColor = GetBalanceColor(ownBalance?.Balance);
            if (!balances.IsSuccess) BalanceError = balances.Error?.Message ?? "Nie udało się pobrać sald. Spróbuj ponownie.";

            var expenses = await expensesTask;
            var latest = expenses.IsSuccess ? expenses.Value!.FirstOrDefault() : null;
            _latestExpenseId = latest?.Id;
            LatestExpenseName = !expenses.IsSuccess ? "Nie udało się pobrać wydatków" : latest?.Name ?? "Nie masz jeszcze wydatków";
            LatestExpenseDescription = latest is null
                ? expenses.IsSuccess ? "Dodaj pierwszy wspólny wydatek." : expenses.Error?.Message ?? "Spróbuj ponownie."
                : $"{latest.TotalThreadCurrency:0.####} {details.Value.CurrencyCode} · {latest.ExpenseDate:dd.MM.yyyy}";
            if (expenses.IsSuccess)
            {
                var recent = await Task.WhenAll(expenses.Value!.Select(async expense =>
                {
                    var expenseDetails = await mediator.Send(new GetExpenseQuery(_thread.ThreadId, expense.Id));
                    // The preview endpoint omits products. Read each displayed expense's
                    // details; on failure retain its real date/amount instead of mock text.
                    var description = expenseDetails.IsSuccess && expenseDetails.Value!.Items.Count > 0
                        ? string.Join(", ", expenseDetails.Value.Items.Select(item => item.Name))
                        : $"{expense.TotalThreadCurrency:0.####} {details.Value.CurrencyCode} · {expense.ExpenseDate:dd.MM.yyyy}";
                    return new RecentExpenseSummaryViewModel(expense.Id, expense.Name, description);
                }));
                foreach (var expense in recent) RecentExpenses.Add(expense);
                HasRecentExpenses = RecentExpenses.Count > 0;
                if (recent.Length > 0) LatestExpenseDescription = recent[0].Description;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = "Nie udało się załadować rachunku. Spróbuj ponownie.";
            HasError = true;
            HasDetails = false;
        }
        finally { IsLoading = false; }
    }

    [RelayCommand(CanExecute = nameof(CanOpenSettlementPlan))]
    private Task OpenSettlementPlanAsync() => _thread is null || !CanOpenSettlementPlan
        ? Task.CompletedTask
        : navigationService.GoToAsync<GroupSettlementPlanViewModel, ThreadNavigationParameter>(_thread);

    [RelayCommand] private Task GoBackAsync() => navigationService.GoBackAsync();
    [RelayCommand] private Task SettingsAsync() => _thread is null ? Task.CompletedTask : navigationService.GoToAsync<ThreadSettingsViewModel, ThreadNavigationParameter>(_thread);
    [RelayCommand] private Task ViewExpensesAsync() => _thread is null ? Task.CompletedTask : navigationService.GoToAsync<ExpenseListViewModel, ThreadNavigationParameter>(_thread);
    [RelayCommand] private Task AddExpenseAsync() => _thread is null ? Task.CompletedTask : navigationService.GoToAsync<ExpenseEditorViewModel, ExpenseNavigationParameter>(new(_thread));
    [RelayCommand] private Task SettleAsync() => _thread is null ? Task.CompletedTask : navigationService.GoToAsync<SettlementViewModel, SettlementNavigationParameter>(new(_thread));
    [RelayCommand] private Task LatestExpenseAsync() => _thread is null || !_latestExpenseId.HasValue
        ? Task.CompletedTask
        : navigationService.GoToAsync<ExpenseDetailViewModel, ExpenseNavigationParameter>(new(_thread, _latestExpenseId));
    [RelayCommand] private Task OpenRecentExpenseAsync(RecentExpenseSummaryViewModel expense) => _thread is null
        ? Task.CompletedTask
        : navigationService.GoToAsync<ExpenseDetailViewModel, ExpenseNavigationParameter>(new(_thread, expense.Id));

    // Chat/messages and debt notifications have no public backend endpoints. Their
    // mockup actions are unavailable instead of showing fabricated messages or sending a fake reminder.
    [RelayCommand] private Task UnavailableChatAsync() => popupService.ShowInfoAsync("Czat", "Czat nie jest jeszcze dostępny.");

    private static string GetBalanceColor(decimal? balance) => balance < 0 ? "#E50B0B" : balance > 0 ? "#00B106" : "#0084FF";
}

public sealed record MemberSummaryViewModel(string Name, string BalanceText, string BalanceColor);
public sealed record RecentExpenseSummaryViewModel(Guid Id, string Name, string Description);
