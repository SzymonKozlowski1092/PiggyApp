using PiggyApp.Mobile.ViewModels.MainApp;

namespace PiggyApp.Mobile.Views.Home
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
