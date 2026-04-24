using CommunityToolkit.Maui.Views;

namespace PiggyApp.Frontend.Mobile.Popups.Common.Dialog;

public partial class PopupDialogInfoPage : Popup
{
	public string Title { get; set; }
	public string Message { get; set; }

    public PopupDialogInfoPage(string title, string message)
	{
		InitializeComponent();
		Title = title;
		Message = message;

		BindingContext = this;
    }

    private async void OnOkClick(object sender, EventArgs e)
    {
		await this.CloseAsync();
    }
}