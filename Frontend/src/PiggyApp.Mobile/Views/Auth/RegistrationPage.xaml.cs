using PiggyApp.Frontend.Presentation.ViewModels.Auth.Registration;

namespace PiggyApp.Mobile.Views.Auth.Registration;

public partial class RegistrationPage : ContentPage
{
	public RegistrationPage(RegistrationViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}