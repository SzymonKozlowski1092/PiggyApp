using PiggyApp.Frontend.Mobile.Views.Auth;
using PiggyApp.Frontend.Mobile.Views.Auth.Registration;

namespace PiggyApp.Frontend.Mobile.Shells;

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