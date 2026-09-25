using PiggyApp.Frontend.Presentation.ViewModels.UserProfile.Create;

namespace PiggyApp.Mobile.Views.Auth.Registration;

public partial class CreatePersonPage : ContentPage
{
	public CreatePersonPage(CreatePersonViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is CreatePersonViewModel viewModel)
            await viewModel.LoadCommand.ExecuteAsync(null);
    }
}
