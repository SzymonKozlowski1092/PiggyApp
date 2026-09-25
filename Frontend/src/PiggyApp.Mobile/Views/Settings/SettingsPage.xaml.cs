using PiggyApp.Frontend.Presentation.ViewModels.Settings;

namespace PiggyApp.Mobile.Views.Settings;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is SettingsViewModel viewModel)
            await viewModel.LoadCommand.ExecuteAsync(null);
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is SettingsViewModel { IsOverview: false } viewModel)
        {
            viewModel.BackCommand.Execute(null);
            return true;
        }
        return base.OnBackButtonPressed();
    }
}
