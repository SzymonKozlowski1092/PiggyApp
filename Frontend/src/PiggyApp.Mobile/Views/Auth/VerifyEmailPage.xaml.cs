using PiggyApp.Frontend.Presentation.ViewModels.Auth;
using PiggyApp.Mobile.Common.Pages;

namespace PiggyApp.Mobile.Views.Auth;

public partial class VerifyEmailPage : ParameterizedContentPage
{
    public VerifyEmailPage(VerifyEmailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}