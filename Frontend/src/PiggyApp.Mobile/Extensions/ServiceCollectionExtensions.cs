using PiggyApp.Mobile.Abstractions.Common.Navigation;
using PiggyApp.Mobile.Common.Navigation;
using PiggyApp.Mobile.ViewModels;
using PiggyApp.Mobile.ViewModels.Auth;
using PiggyApp.Mobile.ViewModels.MainApp;
using PiggyApp.Mobile.Views;
using PiggyApp.Mobile.Views.Home;

namespace PiggyApp.Mobile.Extensions
{
    internal static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMobile(this IServiceCollection services)
        {
            services.AddTransient<LoginViewModel>();
            services.AddTransient<LoginPage>();
            services.AddTransient<HomePageViewModel>();
            services.AddTransient<HomePage>();
            services.AddTransient<StartupPage>();
            services.AddTransient<StartupViewModel>();
            services.AddSingleton<IRootPageService, RootPageService>();

            return services;
        }
    }
}
