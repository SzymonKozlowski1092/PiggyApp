using PiggyApp.Frontend.Presentation.ViewModels.Threads;

namespace PiggyApp.Mobile.Controls.Threads;

public partial class ThreadEditorForm : ContentView
{
    public ThreadEditorForm() => InitializeComponent();

    private async void OnCopyCodeClicked(object? sender, EventArgs e)
    {
        if (BindingContext is ThreadEditorViewModel viewModel && !string.IsNullOrEmpty(viewModel.GeneratedCode))
            await Clipboard.Default.SetTextAsync(viewModel.GeneratedCode);
    }
}
