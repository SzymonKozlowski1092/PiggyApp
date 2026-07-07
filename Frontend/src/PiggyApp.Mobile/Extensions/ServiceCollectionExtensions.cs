using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Mobile.Common.Navigation;
using PiggyApp.Mobile.Common.Services.Storage;
using PiggyApp.Mobile.Popups.Common.Auth;
using PiggyApp.Mobile.Shells;
using PiggyApp.Mobile.Views;
using PiggyApp.Mobile.Views.Auth;
using PiggyApp.Mobile.Views.Auth.Registration;
using PiggyApp.Mobile.Views.Contacts;
using PiggyApp.Mobile.Views.Groups;
using PiggyApp.Mobile.Views.Home;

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
        }

        private static void RegisterViews(IServiceCollection services)
        {
            services.AddTransient<LoginPage>();
            services.AddTransient<HomePage>();
            services.AddTransient<GroupsListPage>();
            services.AddTransient<ContactsListPage>();
            services.AddTransient<StartupPage>();
            services.AddTransient<RegistrationPage>();
            //services.AddTransient<RegistrationSecondStepPage>();
            //services.AddTransient<RegistrationThirdStepPage>();
            services.AddTransient<VerifyEmailPage>();
            services.AddTransient<EmailVerificationInputPopup>();
        }
    }
}
