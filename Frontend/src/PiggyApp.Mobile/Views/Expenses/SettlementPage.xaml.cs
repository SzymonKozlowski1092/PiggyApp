using PiggyApp.Frontend.Presentation.ViewModels.Expenses;
using PiggyApp.Mobile.Common.Pages;

namespace PiggyApp.Mobile.Views.Expenses;

public partial class SettlementPage : ParameterizedContentPage
{
    private readonly SettlementViewModel _viewModel;
    public SettlementPage(SettlementViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

}

