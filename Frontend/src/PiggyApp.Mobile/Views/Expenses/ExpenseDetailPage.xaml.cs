using PiggyApp.Frontend.Presentation.ViewModels.Expenses;
using PiggyApp.Mobile.Common.Pages;

namespace PiggyApp.Mobile.Views.Expenses;

public partial class ExpenseDetailPage : ParameterizedContentPage
{
    private readonly ExpenseDetailViewModel _viewModel;
    private bool _hasAppeared;
    public ExpenseDetailPage(ExpenseDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Navigation parameters trigger the first load; edits require a fresh read on return.
        if (_hasAppeared) await _viewModel.RefreshAsync();
        _hasAppeared = true;
    }

}
