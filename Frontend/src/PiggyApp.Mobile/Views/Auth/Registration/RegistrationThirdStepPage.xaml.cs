using PiggyApp.Mobile.ViewModels.Auth.Registration;

namespace PiggyApp.Mobile.Views.Auth.Registration;

public partial class RegistrationThirdStepPage : ContentPage
{
	public RegistrationThirdStepPage(RegistrationViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}