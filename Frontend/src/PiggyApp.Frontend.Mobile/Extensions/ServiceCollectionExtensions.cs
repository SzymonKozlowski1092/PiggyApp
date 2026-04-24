using PiggyApp.Frontend.Mobile.Abstractions.Common.Navigation;
using PiggyApp.Frontend.Mobile.Abstractions.Common.Validators;
using PiggyApp.Frontend.Mobile.Common.Navigation;
using PiggyApp.Frontend.Mobile.Common.Validators;
using PiggyApp.Frontend.Mobile.Models.Auth.Registration;
using PiggyApp.Frontend.Mobile.Popups.Common.Auth;
using PiggyApp.Frontend.Mobile.Validation;
using PiggyApp.Frontend.Mobile.Validation.Validators;
using PiggyApp.Frontend.Mobile.Validation.Validators.Auth;
using PiggyApp.Frontend.Mobile.ViewModels;
using PiggyApp.Frontend.Mobile.ViewModels.Auth;
using PiggyApp.Frontend.Mobile.ViewModels.Auth.Registration;
using PiggyApp.Frontend.Mobile.ViewModels.MainApp;
using PiggyApp.Frontend.Mobile.Views;
using PiggyApp.Frontend.Mobile.Views.Auth;
using PiggyApp.Frontend.Mobile.Views.Auth.Registration;
using PiggyApp.Frontend.Mobile.Views.Home;

namespace PiggyApp.Frontend.Mobile.Extensions
{
    internal static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMobile(this IServiceCollection services)
        {
            RegisterServices(services);
            RegisterViewModels(services);
            RegisterViews(services);

            return services;
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddSingleton<IRootPageService, RootPageService>();
            services.AddTransient<IValidator<RegistrationAccountStep>, RegistrationAccountStepValidator>();
            services.AddTransient<IValidator<RegistrationPersonStep>, RegistrationPersonStepValidator>();
            services.AddTransient<IValidator<RegistrationProfileStep>, RegistrationProfileStepValidator>();
        }

        private static void RegisterViewModels(IServiceCollection services)
        {
            services.AddTransient<LoginViewModel>();
            services.AddTransient<HomePageViewModel>();
            services.AddTransient<StartupViewModel>();  
            services.AddSingleton<RegistrationViewModel>();
            services.AddTransient<VerifyEmailViewModel>();
            //services.AddTransient<EmailVerificationInputViewModel>();
        }

        private static void RegisterViews(IServiceCollection services)
        {
            services.AddTransient<LoginPage>();
            services.AddTransient<HomePage>();
            services.AddTransient<StartupPage>();
            services.AddTransient<RegistrationFirstStepPage>();
            services.AddTransient<RegistrationSecondStepPage>();
            services.AddTransient<RegistrationThirdStepPage>();
            services.AddTransient<VerifyEmailPage>();
            //services.AddTransient<EmailVerificationInputPopup>();
        }
    }
}
