using PiggyApp.Frontend.Mobile.ViewModels.Auth.Registration;

namespace PiggyApp.Frontend.Mobile.Views.Auth.Registration;

public partial class RegistrationThirdStepPage : ContentPage
{
	public RegistrationThirdStepPage(RegistrationViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}