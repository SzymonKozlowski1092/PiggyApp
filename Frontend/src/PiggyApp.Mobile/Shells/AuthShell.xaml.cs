using PiggyApp.Mobile.Views.Auth;
using PiggyApp.Mobile.Views.Auth.Registration;

namespace PiggyApp.Mobile.Shells;

public partial class AuthShell : Shell
{
	public AuthShell()
	{
		InitializeComponent();
		Shell.SetNavBarIsVisible(this, false);

		Routing.RegisterRoute(nameof(RegistrationFirstStepPage), typeof(RegistrationFirstStepPage));
        Routing.RegisterRoute(nameof(RegistrationSecondStepPage), typeof(RegistrationSecondStepPage));
        Routing.RegisterRoute(nameof(RegistrationThirdStepPage), typeof(RegistrationThirdStepPage));
        Routing.RegisterRoute(nameof(VerifyEmailPage), typeof(VerifyEmailPage));
    }
}