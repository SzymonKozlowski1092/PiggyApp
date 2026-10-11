using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Expenses.Queries;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses.Parameters;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Expenses;

public partial class ExpenseListViewModel(IMediator mediator, INavigationService navigationService)
    : ObservableObject, IParameterReceiver<ThreadNavigationParameter>
{
    private const int PageSize = 20;
    private ThreadNavigationParameter? _thread;
    private Guid? _cursor;

    public ObservableCollection<ExpenseListItemViewModel> Expenses { get; } = [];

    [ObservableProperty]
    public partial string ThreadName { get; set; } = string.Empty;
    [ObservableProperty]
    public partial bool IsLoading { get; set; }
    [ObservableProperty]
    public partial bool CanLoadMore { get; set; }
    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;
    [ObservableProperty]
    public partial bool IsEmpty { get; set; }

    public async Task Initialize(ThreadNavigationParameter parameter)
    {
        if (_thread?.ThreadId == parameter.ThreadId) return;
        _thread = parameter;
        ThreadName = parameter.Name;
        await LoadAsync(true);
    }

    [RelayCommand]
    public Task RefreshAsync() => LoadAsync(true);

    [RelayCommand]
    private Task LoadMoreAsync() => CanLoadMore ? LoadAsync(false) : Task.CompletedTask;

    private async Task LoadAsync(bool reset)
    {
        if (_thread is null || IsLoading) return;
        IsLoading = true;
        ErrorMessage = string.Empty;
        if (reset)
        {
            Expenses.Clear();
            _cursor = null;
            CanLoadMore = false;
            IsEmpty = false;
        }
        try
        {
            var result = await mediator.Send(new GetExpensesQuery(_thread.ThreadId, reset ? null : _cursor, PageSize));
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error?.Message ?? "Nie udało się pobrać wydatków.";
                return;
            }
            var expenses = result.Value!;
            foreach (var expense in expenses)
            {
                // Figma: pod nazwą była lista produktów. ExpensePreview nie zwraca Items;
                // pokazujemy prawdziwą datę i kwotę, a produkty są dostępne w podglądzie.
                Expenses.Add(new(expense.Id, expense.Name,
                    expense.ExpenseDate.ToLocalTime().ToString("dd.MM.yyyy"),
                    ExpenseAmount.Format(expense.TotalOriginalCurrency, expense.OriginalCurrencyCode)));
            }
            _cursor = expenses.LastOrDefault()?.Id;
            CanLoadMore = expenses.Count == PageSize;
            IsEmpty = Expenses.Count == 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = "Nie udało się pobrać wydatków. Spróbuj ponownie.";
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private Task OpenAsync(ExpenseListItemViewModel item)
        => _thread is null ? Task.CompletedTask
            : navigationService.GoToAsync<ExpenseDetailViewModel, ExpenseNavigationParameter>(new(_thread, item.Id));

    [RelayCommand]
    private Task CreateAsync()
        => _thread is null ? Task.CompletedTask
            : navigationService.GoToAsync<ExpenseEditorViewModel, ExpenseNavigationParameter>(new(_thread));

    [RelayCommand]
    private Task CloseAsync() => navigationService.GoBackAsync();
}
