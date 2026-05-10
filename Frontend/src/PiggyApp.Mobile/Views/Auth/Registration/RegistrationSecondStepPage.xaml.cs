using PiggyApp.Mobile.ViewModels.Auth.Registration;

namespace PiggyApp.Mobile.Views.Auth.Registration;

public partial class RegistrationSecondStepPage : ContentPage
{
	public RegistrationSecondStepPage(RegistrationViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}