using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Expenses.Queries;
using PiggyApp.Frontend.Application.Threads.Queries.GetThreadDetails;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Expenses;

public partial class ExpenseDetailViewModel(
    IMediator mediator, ISecureStorageService secureStorage,
    INavigationService navigationService) : ObservableObject, IParameterReceiver<ExpenseNavigationParameter>
{
    private ExpenseNavigationParameter? _parameter;
    public ObservableCollection<ExpenseItemDetailViewModel> Items { get; } = [];

    [ObservableProperty] public partial string ExpenseName { get; set; } = string.Empty;
    [ObservableProperty] public partial string CurrencyCode { get; set; } = string.Empty;
    [ObservableProperty] public partial string ExpenseDate { get; set; } = string.Empty;
    [ObservableProperty] public partial string Total { get; set; } = string.Empty;
    [ObservableProperty] public partial string PayersText { get; set; } = string.Empty;
    [ObservableProperty] public partial string ErrorMessage { get; set; } = string.Empty;
    [ObservableProperty] public partial bool IsLoading { get; set; }
    [ObservableProperty] public partial bool HasLoaded { get; set; }
    [ObservableProperty] public partial bool CanEdit { get; set; }
    [ObservableProperty] public partial bool IsEmpty { get; set; }

    public async Task Initialize(ExpenseNavigationParameter parameter)
    {
        if (_parameter?.Thread.ThreadId == parameter.Thread.ThreadId &&
            _parameter?.ExpenseId == parameter.ExpenseId) return;
        _parameter = parameter;
        await RefreshAsync();
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        if (_parameter?.ExpenseId is not Guid expenseId || IsLoading) return;
        IsLoading = true;
        ErrorMessage = string.Empty;
        ResetDetails();
        try
        {
            var detailTask = mediator.Send(new GetExpenseQuery(_parameter.Thread.ThreadId, expenseId));
            var threadTask = mediator.Send(new GetThreadDetailsQuery(_parameter.Thread.ThreadId));
            await Task.WhenAll(detailTask, threadTask);
            var detail = await detailTask;
            var thread = await threadTask;
            if (!detail.IsSuccess || !thread.IsSuccess)
            {
                ErrorMessage = detail.Error?.Message ?? thread.Error?.Message ?? "Nie udało się pobrać wydatku.";
                return;
            }
            var expense = detail.Value!;
            var members = thread.Value!.Members.ToDictionary(member => member.Id, member => member.DisplayName);
            string MemberName(Guid id) => members.GetValueOrDefault(id, "Uczestnik");
            ExpenseName = expense.Name;
            CurrencyCode = expense.OriginalCurrencyCode;
            ExpenseDate = expense.ExpenseDate.ToLocalTime().ToString("dd.MM.yyyy");
            Total = ExpenseAmount.Format(expense.TotalOriginalCurrency, expense.OriginalCurrencyCode);
            PayersText = string.Join(Environment.NewLine, expense.Payers.Select(payer =>
                $"{MemberName(payer.ThreadMemberId)}: {ExpenseAmount.Format(payer.AmountPaidOriginalCurrency, CurrencyCode)}"));
            Items.Clear();
            foreach (var item in expense.Items.OrderBy(item => item.Position))
                Items.Add(new ExpenseItemDetailViewModel
                {
                    Name = item.Name,
                    UnitCost = ExpenseAmount.Format(item.UnitCostOriginalCurrency, CurrencyCode),
                    Quantity = item.Quantity.ToString("0.########", CultureInfo.CurrentCulture),
                    Total = ExpenseAmount.Format(item.LineTotalOriginalCurrency, CurrencyCode),
                    Allocations = item.Allocations.Select(allocation =>
                        $"{MemberName(allocation.ThreadMemberId)}: {ExpenseAmount.Format(allocation.AmountOwedOriginalCurrency, CurrencyCode)}").ToArray()
                });
            var userId = await secureStorage.GetUserIdAsync();
            var myMember = userId.HasValue && userId.Value != Guid.Empty
                ? thread.Value.Members.FirstOrDefault(member => member.ProfileId == userId.Value)
                : null;
            // Match the API: the author keeps edit access even when somebody else paid.
            CanEdit = myMember is not null && myMember.Id != Guid.Empty &&
                (expense.CreatedByThreadMemberId == myMember.Id ||
                 expense.Payers.Any(payer => payer.ThreadMemberId == myMember.Id));
            IsEmpty = Items.Count == 0;
            HasLoaded = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ResetDetails();
            ErrorMessage = "Nie udało się pobrać wydatku. Spróbuj ponownie.";
        }
        finally { IsLoading = false; }
    }

    private void ResetDetails()
    {
        CanEdit = false;
        HasLoaded = false;
        IsEmpty = false;
        Items.Clear();
        ExpenseName = CurrencyCode = ExpenseDate = Total = PayersText = string.Empty;
    }

    [RelayCommand]
    private Task EditAsync() => HasLoaded && CanEdit && !IsLoading && _parameter is not null
        ? navigationService.GoToAsync<ExpenseEditorViewModel, ExpenseNavigationParameter>(_parameter)
        : Task.CompletedTask;

    [RelayCommand]
    private Task CloseAsync() => navigationService.GoBackAsync();
}
