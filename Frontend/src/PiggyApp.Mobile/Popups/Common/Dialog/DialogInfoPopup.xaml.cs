using CommunityToolkit.Maui.Views;

namespace PiggyApp.Mobile.Popups.Common.Dialog;

public partial class DialogInfoPopup : Popup
{
    public string Title { get; }
    public string Message { get; }
    public string ButtonText { get; }

    public DialogInfoPopup(
        string title,
        string message,
        string buttonText = "OK")
    {
        InitializeComponent();

        Title = title;
        Message = message;
        ButtonText = buttonText;

        BindingContext = this;
    }

    private async void OnOkClick(object? sender, EventArgs e)
    {
        await this.CloseAsync();
    }
}
