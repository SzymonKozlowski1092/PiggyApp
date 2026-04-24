using PiggyApp.Frontend.Mobile.ViewModels.MainApp;

namespace PiggyApp.Frontend.Mobile.Views.Home
{
    public partial class HomePage : ContentPage
    {
        public HomePage(HomePageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
