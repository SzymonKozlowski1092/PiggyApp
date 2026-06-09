using PiggyApp.Frontend.Presentation.ViewModels.UserProfile.Create;

namespace PiggyApp.Mobile.Views.Auth.Registration;

public partial class CreatePersonPage : ContentPage
{
	public CreatePersonPage(CreatePersonViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}