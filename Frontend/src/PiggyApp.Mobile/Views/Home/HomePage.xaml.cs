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

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ((HomeViewModel)BindingContext).LoadCommand.ExecuteAsync(null);
        }

        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);
            // Keep the Figma header at its designed size while fitting compact phones.
            var compact = width < 370;
            BrandLogo.WidthRequest = BrandLogo.HeightRequest = compact ? 64 : 91;
            BrandTitle.FontSize = compact ? 26 : 32;
        }
    }
}
