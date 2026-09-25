using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Backend.Shared.Application.Behaviors;
using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Application.Expenses.Factories;

namespace PiggyApp.Expenses.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(ServiceCollectionExtensions).Assembly;
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
            services.AddAutoMapper(cfg => cfg.AddMaps(assembly));
            services.AddValidatorsFromAssembly(assembly);
            services.AddScoped<IExpenseFactory, ExpenseFactory>();

            return services;
        }
    }
}
