using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Presentation.Models.Auth.Registration;
using PiggyApp.Frontend.Presentation.Validation;
using PiggyApp.Frontend.Presentation.Validation.Validators.Auth;
using PiggyApp.Frontend.Presentation.ViewModels;
using PiggyApp.Frontend.Presentation.ViewModels.Auth;
using PiggyApp.Frontend.Presentation.ViewModels.Auth.Registration;
using PiggyApp.Frontend.Presentation.ViewModels.Contacts;
using PiggyApp.Frontend.Presentation.ViewModels.Groups;
using PiggyApp.Frontend.Presentation.ViewModels.Home;
using PiggyApp.Frontend.Presentation.ViewModels.MainApp;
using PiggyApp.Frontend.Presentation.ViewModels.UserProfile.Create;

namespace PiggyApp.Frontend.Presentation.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services)
        {
            services.AddTransient<StartupViewModel>();
            services.AddTransient<HomeViewModel>();
            services.AddTransient<RegistrationViewModel>();
            services.AddTransient<VerifyEmailViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<EmailVerificationInputViewModel>();
            services.AddTransient<IValidator<RegistrationModel>, RegistrationModelValidator>();
            services.AddTransient<CreatePersonViewModel>();
            services.AddTransient<CreateProfileViewModel>();
            services.AddTransient<AppStartupViewModel>();
            services.AddTransient<GroupsListViewModel>();
            services.AddTransient<ContactsListViewModel>();
            //services.AddTransient<IValidator<RegistrationPersonStep>, CreatePersonValidator>();
            //services.AddTransient<IValidator<RegistrationProfileStep>, RegistrationProfileStepValidator>();
            return services;
        }
    }
}
