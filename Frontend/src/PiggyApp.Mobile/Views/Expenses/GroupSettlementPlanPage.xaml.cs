using PiggyApp.Frontend.Presentation.ViewModels.Expenses;
using PiggyApp.Mobile.Common.Pages;

namespace PiggyApp.Mobile.Views.Expenses;

public partial class GroupSettlementPlanPage : ParameterizedContentPage
{
    private readonly GroupSettlementPlanViewModel _viewModel;
    private bool _hasAppeared;

    public GroupSettlementPlanPage(GroupSettlementPlanViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Navigation parameters initiate the first calculation.
        if (_hasAppeared) await _viewModel.RefreshAsync();
        _hasAppeared = true;
    }

    protected override void OnDisappearing()
    {
        _viewModel.CancelCalculation();
        base.OnDisappearing();
    }
}
