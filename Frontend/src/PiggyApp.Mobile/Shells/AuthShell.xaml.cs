namespace PiggyApp.Mobile.Shells;

public partial class AuthShell : Shell
{
	public AuthShell()
	{
		InitializeComponent();
		Shell.SetNavBarIsVisible(this, false);
	}
}