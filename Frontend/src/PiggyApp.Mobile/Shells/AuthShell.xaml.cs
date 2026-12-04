using PiggyApp.Mobile.Views.Auth;
using PiggyApp.Mobile.Views.Auth.Registration;

namespace PiggyApp.Mobile.Shells;

public partial class AuthShell : Shell
{
	public AuthShell()
	{
		InitializeComponent();
		Shell.SetNavBarIsVisible(this, false);

		Routing.RegisterRoute(nameof(RegistrationPage), typeof(RegistrationPage));
        Routing.RegisterRoute(nameof(VerifyEmailPage), typeof(VerifyEmailPage));
        Routing.RegisterRoute(nameof(RegistrationCompletePage), typeof(RegistrationCompletePage));
        Routing.RegisterRoute(nameof(PasswordResetPage), typeof(PasswordResetPage));
    }
}
