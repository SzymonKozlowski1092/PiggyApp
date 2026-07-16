using PiggyApp.Mobile.Views.Auth.Registration;
using PiggyApp.Mobile.Views.Home;
using PiggyApp.Mobile.Views.Threads;

namespace PiggyApp.Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Shell.SetNavBarIsVisible(this, false);

            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(CreatePersonPage), typeof(CreatePersonPage));
            Routing.RegisterRoute(nameof(CreateProfilePage), typeof(CreateProfilePage));
            Routing.RegisterRoute(nameof(ThreadsListPage), typeof(ThreadsListPage));
        }
    }
}
