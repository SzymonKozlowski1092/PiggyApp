using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using PiggyApp.Shared.Integrations.ThreadsService.Extensions;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Infrastructure.Extensions;
using PiggyApp.Expenses.Application.Abstractions;
using PiggyApp.Expenses.Infrastructure.Persistance;
using PiggyApp.Expenses.Infrastructure.Services.Auth;
using System.Security.Cryptography;
using PiggyApp.Expenses.Domain.Repositories;
using PiggyApp.Expenses.Infrastructure.Repositories;
using PiggyApp.Shared.Integrations.Currencies.Extensions;
using PiggyApp.Shared.Integrations.Ocr.Extensions;
using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Domain.Services;
using PiggyApp.Expenses.Infrastructure.Services;

namespace PiggyApp.Expenses.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
        {
            builder.Services.AddSharedInfrastructure();

            builder.Services.AddDbContext<ExpensesDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("piggyapp-expenses")));
            builder.EnrichSqlServerDbContext<ExpensesDbContext>();

            builder.Services.AddPersistance();
            builder.Services.AddServices();
            builder.Services.AddOcr(builder.Configuration);

            var publicKeyPem = builder.Configuration["Jwt:PublicKeyPem"];

            var rsa = RSA.Create();
            rsa.ImportFromPem(publicKeyPem);

            var key = new RsaSecurityKey(rsa);

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],

                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["Jwt:Audience"],

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = key,

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

            builder.Services.AddAuthorization();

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
            services.AddScoped<IUserContext, UserContext>();
            services.AddScoped<IBalanceCalculator, BalanceCalculator>();
            services.AddCurrenciesFxRateService();
            services.AddCurrenciesGrpcClient();
            services.AddThreadClient();
            services.AddThreadMemberClient();

            return services;
        }
    }
}
