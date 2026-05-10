using PiggyApp.Mobile.ViewModels.Auth;

namespace PiggyApp.Mobile.Views.Auth;

public partial class VerifyEmailPage : ContentPage
{
	public VerifyEmailPage(VerifyEmailViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}