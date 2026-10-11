using PiggyApp.Frontend.Presentation.ViewModels.Auth;

namespace PiggyApp.Mobile.Views.Auth;

public partial class RegistrationCompletePage : ContentPage
{
    public RegistrationCompletePage(RegistrationCompleteViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
