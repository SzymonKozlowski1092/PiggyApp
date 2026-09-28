using PiggyApp.Mobile.Views.Auth.Registration;
using PiggyApp.Mobile.Views.Home;
using PiggyApp.Mobile.Views.Threads;
using PiggyApp.Mobile.Views.Settings;
using PiggyApp.Mobile.Views.Expenses;

namespace PiggyApp.Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Shell.SetNavBarIsVisible(this, false);

            // Root routes are already supplied by ShellContent in AppShell.xaml.
            Routing.RegisterRoute(nameof(ThreadDetailsPage), typeof(ThreadDetailsPage));
            Routing.RegisterRoute(nameof(ThreadEditorPage), typeof(ThreadEditorPage));
            Routing.RegisterRoute(nameof(ThreadSettingsPage), typeof(ThreadSettingsPage));
            Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
            Routing.RegisterRoute(nameof(ExpenseListPage), typeof(ExpenseListPage));
            Routing.RegisterRoute(nameof(ExpenseDetailPage), typeof(ExpenseDetailPage));
            Routing.RegisterRoute(nameof(ExpenseEditorPage), typeof(ExpenseEditorPage));
            Routing.RegisterRoute(nameof(SettlementPage), typeof(SettlementPage));
            Routing.RegisterRoute(nameof(GroupSettlementPlanPage), typeof(GroupSettlementPlanPage));
        }
    }
}
