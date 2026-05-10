using PiggyApp.Mobile.ViewModels.Auth.Registration;

namespace PiggyApp.Mobile.Views.Auth.Registration;

public partial class RegistrationFirstStepPage : ContentPage
{
	public RegistrationFirstStepPage(RegistrationViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}