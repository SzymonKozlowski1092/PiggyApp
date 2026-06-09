using PiggyApp.Frontend.Presentation.ViewModels.UserProfile.Create;

namespace PiggyApp.Mobile.Views.Auth.Registration;

public partial class CreateProfilePage : ContentPage
{
	public CreateProfilePage(CreateProfileViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}