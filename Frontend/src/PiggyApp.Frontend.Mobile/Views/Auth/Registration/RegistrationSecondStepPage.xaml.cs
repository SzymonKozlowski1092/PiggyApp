using PiggyApp.Frontend.Mobile.ViewModels.Auth.Registration;

namespace PiggyApp.Frontend.Mobile.Views.Auth.Registration;

public partial class RegistrationSecondStepPage : ContentPage
{
	public RegistrationSecondStepPage(RegistrationViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}