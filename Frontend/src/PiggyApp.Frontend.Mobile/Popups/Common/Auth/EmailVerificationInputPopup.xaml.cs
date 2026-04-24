using CommunityToolkit.Maui.Views;
using PiggyApp.Frontend.Mobile.ViewModels.Auth;

namespace PiggyApp.Frontend.Mobile.Popups.Common.Auth;

public partial class EmailVerificationInputPopup : Popup
{
	public EmailVerificationInputPopup(EmailVerificationInputViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
		vm.Popup = this;
	}
}