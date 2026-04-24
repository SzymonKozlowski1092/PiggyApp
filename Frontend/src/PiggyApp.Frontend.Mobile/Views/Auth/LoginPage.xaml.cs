using PiggyApp.Frontend.Mobile.ViewModels.Auth;

namespace PiggyApp.Frontend.Mobile.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}