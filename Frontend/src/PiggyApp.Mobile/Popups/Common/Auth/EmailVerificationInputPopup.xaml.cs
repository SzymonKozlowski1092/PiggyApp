using CommunityToolkit.Maui.Views;
using PiggyApp.Mobile.ViewModels.Auth;

namespace PiggyApp.Mobile.Popups.Common.Auth;

public partial class EmailVerificationInputPopup : Popup
{
	public EmailVerificationInputPopup(EmailVerificationInputViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
		vm.Popup = this;
	}
}