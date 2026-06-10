using PiggyApp.Frontend.Presentation.ViewModels.Auth;

namespace PiggyApp.Mobile.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}