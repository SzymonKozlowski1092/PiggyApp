using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using PiggyApp.Backend.CurrenciesService.Abstractions;
using PiggyApp.Backend.CurrenciesService.Services;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Infrastructure.Extensions;
using PiggyApp.Expenses.Application.Abstractions;
using PiggyApp.Expenses.Application.Abstractions.Services;
using PiggyApp.Expenses.Infrastructure.Persistance;
using PiggyApp.Expenses.Infrastructure.Services.Auth;
using PiggyApp.Expenses.Infrastructure.Services.GrpcClients;
using System.Security.Cryptography;
using UserProfile.Currencies.Grpc;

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
            builder.Services.AddGrpcClient<CurrenciesGrpc.CurrenciesGrpcClient>(options =>
            {
                options.Address = new Uri("https://user-profile-api");
            });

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

            return services;
        }

        private static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IUserContext, UserContext>();
            services.AddScoped<ICurrencyCatalog, GrpcCurrencyCatalog>();
            services.AddScoped<ICurrenciesFxRateService, CurrenciesFxRateService>();

            return services;
        }
    }
}
