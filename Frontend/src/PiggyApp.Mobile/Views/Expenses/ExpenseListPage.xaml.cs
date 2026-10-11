using PiggyApp.Frontend.Presentation.ViewModels.Expenses;
using PiggyApp.Mobile.Common.Pages;

namespace PiggyApp.Mobile.Views.Expenses;

public partial class ExpenseListPage : ParameterizedContentPage
{
    private readonly ExpenseListViewModel _viewModel;
    private bool _hasAppeared;
    public ExpenseListPage(ExpenseListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Initialize owns the first load; returning from a detail/editor refreshes the list.
        if (_hasAppeared) await _viewModel.RefreshAsync();
        _hasAppeared = true;
    }

}
