using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Mobile.Common.Navigation;
using PiggyApp.Mobile.Common.Services.Storage;
using PiggyApp.Mobile.Popups.Common.Auth;
using PiggyApp.Mobile.Shells;
using PiggyApp.Mobile.Views;
using PiggyApp.Mobile.Views.Auth;
using PiggyApp.Mobile.Views.Auth.Registration;
using PiggyApp.Mobile.Views.Home;
using PiggyApp.Mobile.Views.Threads;
using PiggyApp.Mobile.Views.Settings;
using PiggyApp.Mobile.Views.Expenses;
using PiggyApp.Frontend.Presentation.Abstractions.Preferences;
using PiggyApp.Frontend.Presentation.Abstractions.Media;
using PiggyApp.Mobile.Common.Services;

namespace PiggyApp.Mobile.Extensions
{
    internal static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMobile(this IServiceCollection services)
        {
            RegisterServices(services);
            RegisterViews(services);
            services.AddTransient<AppShell>();
            services.AddTransient<AuthShell>();

            return services;
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddSingleton<IShellService, ShellService>();
            services.AddSingleton<IPopupService, PopupService>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<ISecureStorageService, SecureStorageService>();
            services.AddSingleton<IThemePreferenceService, ThemePreferenceService>();
            services.AddSingleton<IReceiptPhotoPicker, ReceiptPhotoPicker>();
        }

        private static void RegisterViews(IServiceCollection services)
        {
            services.AddTransient<LoginPage>();
            services.AddTransient<PasswordResetPage>();
            services.AddTransient<HomePage>();
            services.AddTransient<ThreadsListPage>();
            services.AddTransient<ThreadDetailsPage>();
            services.AddTransient<ThreadEditorPage>();
            services.AddTransient<ThreadSettingsPage>();
            services.AddTransient<SettingsPage>();
            services.AddTransient<RegistrationCompletePage>();
            services.AddTransient<CreatePersonPage>();
            services.AddTransient<CreateProfilePage>();
            services.AddTransient<AppStartupPage>();
            services.AddTransient<ExpenseListPage>();
            services.AddTransient<ExpenseDetailPage>();
            services.AddTransient<ExpenseEditorPage>();
            services.AddTransient<SettlementPage>();
            services.AddTransient<GroupSettlementPlanPage>();
            services.AddTransient<StartupPage>();
            services.AddTransient<RegistrationPage>();
            //services.AddTransient<RegistrationSecondStepPage>();
            //services.AddTransient<RegistrationThirdStepPage>();
            services.AddTransient<VerifyEmailPage>();
            services.AddTransient<EmailVerificationInputPopup>();
        }
    }
}
