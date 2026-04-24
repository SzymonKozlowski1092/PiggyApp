using PiggyApp.Frontend.Mobile.ViewModels.Auth.Registration;

namespace PiggyApp.Frontend.Mobile.Views.Auth.Registration;

public partial class RegistrationFirstStepPage : ContentPage
{
	public RegistrationFirstStepPage(RegistrationViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}