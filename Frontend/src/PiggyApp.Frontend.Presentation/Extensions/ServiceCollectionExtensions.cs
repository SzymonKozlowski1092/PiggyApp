using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Presentation.Models.Auth.Registration;
using PiggyApp.Frontend.Presentation.Validation;
using PiggyApp.Frontend.Presentation.Validation.Validators.Auth;
using PiggyApp.Frontend.Presentation.ViewModels;
using PiggyApp.Frontend.Presentation.ViewModels.Auth;
using PiggyApp.Frontend.Presentation.ViewModels.Auth.Registration;
using PiggyApp.Frontend.Presentation.ViewModels.Home;
using PiggyApp.Frontend.Presentation.ViewModels.MainApp;
using PiggyApp.Frontend.Presentation.ViewModels.Threads;
using PiggyApp.Frontend.Presentation.ViewModels.Settings;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses;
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
            services.AddTransient<PasswordResetViewModel>();
            services.AddTransient<EmailVerificationInputViewModel>();
            services.AddTransient<IValidator<RegistrationModel>, RegistrationModelValidator>();
            services.AddTransient<CreatePersonViewModel>();
            services.AddTransient<CreateProfileViewModel>();
            services.AddTransient<AppStartupViewModel>();
            services.AddTransient<ThreadsListViewModel>();
            services.AddTransient<ThreadDetailsViewModel>();
            services.AddTransient<ThreadEditorViewModel>();
            services.AddTransient<ThreadSettingsViewModel>();
            services.AddTransient<SettingsViewModel>();
            services.AddTransient<RegistrationCompleteViewModel>();
            services.AddTransient<ExpenseListViewModel>();
            services.AddTransient<ExpenseDetailViewModel>();
            services.AddTransient<ExpenseEditorViewModel>();
            services.AddTransient<SettlementViewModel>();
            services.AddTransient<GroupSettlementPlanViewModel>();
            //services.AddTransient<IValidator<RegistrationPersonStep>, CreatePersonValidator>();
            //services.AddTransient<IValidator<RegistrationProfileStep>, RegistrationProfileStepValidator>();
            return services;
        }
    }
}
