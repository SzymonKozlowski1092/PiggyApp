using PiggyApp.Frontend.Presentation.ViewModels.MainApp;

namespace PiggyApp.Mobile.Views.Home
{
    public partial class HomePage : ContentPage
    {
        public HomePage(HomeViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
