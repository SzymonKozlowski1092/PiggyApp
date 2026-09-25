using PiggyApp.Frontend.Presentation.ViewModels.Threads;
using PiggyApp.Mobile.Common.Pages;

namespace PiggyApp.Mobile.Views.Threads;

public partial class ThreadSettingsPage : ParameterizedContentPage
{
    private readonly ThreadSettingsViewModel _viewModel;
    public ThreadSettingsPage(ThreadSettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    private async void OnCopyCodeClicked(object? sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(_viewModel.InviteCode))
            await Clipboard.Default.SetTextAsync(_viewModel.InviteCode);
    }
}
