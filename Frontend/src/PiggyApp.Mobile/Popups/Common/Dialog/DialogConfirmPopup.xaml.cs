using CommunityToolkit.Maui.Views;

namespace PiggyApp.Mobile.Popups.Common.Dialog;

public partial class DialogConfirmPopup : Popup
{
    private readonly TaskCompletionSource<bool> _tcs = new();

    public string Title { get; }
    public string Message { get; }
    public string AcceptText { get; }
    public string CancelText { get; }

    public Task<bool> Result => _tcs.Task;

    public DialogConfirmPopup(
        string title,
        string message,
        string accept = "OK",
        string cancel = "Anuluj")
    {
        InitializeComponent();

        Title = title;
        Message = message;
        AcceptText = accept;
        CancelText = cancel;

        BindingContext = this;
    }

    private async void OnAcceptClick(object? sender, EventArgs e)
    {
        _tcs.TrySetResult(true);
        await this.CloseAsync();
    }

    private async void OnCancelClick(object? sender, EventArgs e)
    {
        _tcs.TrySetResult(false);
        await this.CloseAsync();
    }
}
