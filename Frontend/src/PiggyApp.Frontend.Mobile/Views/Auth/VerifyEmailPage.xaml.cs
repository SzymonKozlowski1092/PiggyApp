using PiggyApp.Frontend.Mobile.ViewModels.Auth;

namespace PiggyApp.Frontend.Mobile.Views.Auth;

public partial class VerifyEmailPage : ContentPage
{
	public VerifyEmailPage(VerifyEmailViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}