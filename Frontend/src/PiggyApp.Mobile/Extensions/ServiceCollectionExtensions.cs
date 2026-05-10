using PiggyApp.Mobile.Abstractions.Common.Navigation;
using PiggyApp.Mobile.Abstractions.Common.Validators;
using PiggyApp.Mobile.Common.Navigation;
using PiggyApp.Mobile.Common.Validators;
using PiggyApp.Mobile.Models.Auth.Registration;
using PiggyApp.Mobile.Popups.Common.Auth;
using PiggyApp.Mobile.Validation;
using PiggyApp.Mobile.Validation.Validators;
using PiggyApp.Mobile.Validation.Validators.Auth;
using PiggyApp.Mobile.ViewModels;
using PiggyApp.Mobile.ViewModels.Auth;
using PiggyApp.Mobile.ViewModels.Auth.Registration;
using PiggyApp.Mobile.ViewModels.MainApp;
using PiggyApp.Mobile.Views;
using PiggyApp.Mobile.Views.Auth;
using PiggyApp.Mobile.Views.Auth.Registration;
using PiggyApp.Mobile.Views.Home;

namespace PiggyApp.Mobile.Extensions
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
