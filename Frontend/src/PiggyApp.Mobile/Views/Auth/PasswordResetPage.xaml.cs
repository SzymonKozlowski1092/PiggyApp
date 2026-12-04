using PiggyApp.Frontend.Presentation.ViewModels.Auth;
using PiggyApp.Mobile.Common.Pages;

namespace PiggyApp.Mobile.Views.Auth;

public partial class PasswordResetPage : ParameterizedContentPage
{
    private readonly PasswordResetViewModel _viewModel;

    public PasswordResetPage(PasswordResetViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override bool OnBackButtonPressed() => _viewModel.IsBusy || base.OnBackButtonPressed();
}
