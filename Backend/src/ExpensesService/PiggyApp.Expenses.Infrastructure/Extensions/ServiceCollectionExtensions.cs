using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PiggyApp.Expenses.Application.Abstractions;
using PiggyApp.Expenses.Infrastructure.Persistance;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Infrastructure.Repositories;
using PiggyApp.Shared.Integrations.Currencies.Extensions;
using PiggyApp.Shared.Integrations.Ocr.Extensions;
using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Domain.Services;
using PiggyApp.Expenses.Infrastructure.Services;
using PiggyApp.Expenses.Infrastructure.Services.Auth;

namespace PiggyApp.Expenses.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
        {
            builder.Services.AddExpensesPersistence(builder.Configuration);

            builder.Services.AddPersistance();
            builder.Services.AddServices();
            builder.Services.AddOcr(builder.Configuration);

            return builder;
        }

        private static IServiceCollection AddPersistance(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<ISettlementRepository, SettlementRepository>();

            return services;
        }

        private static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IExpenseAuthorizationService, ExpenseAuthorizationService>();
            services.AddScoped<IBalanceCalculator, BalanceCalculator>();
            services.AddCurrenciesFxRateService();

            return services;
        }
    }
}
