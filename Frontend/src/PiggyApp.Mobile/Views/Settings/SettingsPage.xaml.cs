using System.ComponentModel;
using PiggyApp.Frontend.Presentation.ViewModels.Settings;

namespace PiggyApp.Mobile.Views.Settings;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        viewModel.PropertyChanged += OnSettingsChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is SettingsViewModel viewModel && !viewModel.OpenSectionCommand.IsRunning)
            await viewModel.LoadCommand.ExecuteAsync(null);
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is SettingsViewModel viewModel)
        {
            if (!viewModel.CanNavigate) return true;
            if (viewModel.IsOverview && !viewModel.IsBusy) return base.OnBackButtonPressed();

            viewModel.BackCommand.Execute(null);
            return true;
        }
        return base.OnBackButtonPressed();
    }

    private async void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SettingsViewModel.Section))
            await SettingsScroll.ScrollToAsync(0, 0, animated: false);
    }
}
