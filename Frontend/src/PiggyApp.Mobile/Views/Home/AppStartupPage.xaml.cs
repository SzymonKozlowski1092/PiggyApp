using PiggyApp.Frontend.Presentation.ViewModels.Home;

namespace PiggyApp.Mobile.Views.Home;

public partial class AppStartupPage : ContentPage
{
    private readonly AppStartupViewModel _viewModel;

    public AppStartupPage(AppStartupViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.InitializeAsync();
    }
}