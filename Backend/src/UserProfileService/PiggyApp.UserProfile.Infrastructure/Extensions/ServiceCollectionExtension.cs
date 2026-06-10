using IdentityService.Grpc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Identity.Infrastructure.Repository;
using PiggyApp.UserProfile.API.Extensions;
using PiggyApp.UserProfile.Application.Abstractions.Persistence;
using PiggyApp.UserProfile.Application.Abstractions.Services;
using PiggyApp.UserProfile.Domain.Repositories;
using PiggyApp.UserProfile.Infrastructure.Persistence;
using PiggyApp.UserProfile.Infrastructure.Repositories;
using PiggyApp.UserProfile.Infrastructure.Services.Auth;
using PiggyApp.UserProfile.Infrastructure.Services.GrpcServices;
using System.Security.Cryptography;

namespace PiggyApp.UserProfile.Infrastructure.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
        {
            builder.Services.AddDbContext<UserProfileDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("piggyapp-user-profile")));
            builder.EnrichSqlServerDbContext<UserProfileDbContext>();

            builder.AddGrpcClients();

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

                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            Console.WriteLine($"JWT auth failed: {context.Exception.Message}");
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = context =>
                        {
                            Console.WriteLine("JWT token validated successfully");
                            return Task.CompletedTask;
                        },
                        OnMessageReceived = context =>
                        {
                            Console.WriteLine($"Authorization header: {context.Request.Headers.Authorization}");
                            return Task.CompletedTask;
                        }
                    };
                });
            builder.Services.AddAuthorization();

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IPersonsRepository, PersonsRepository>();
            builder.Services.AddScoped<IProfilesRepository, ProfilesRepository>();
            builder.Services.AddScoped<IUserPreferencesRepository, UserPreferencesRepository>();
            builder.Services.AddScoped<ILanguagesRepository, LanguagesRepository>();
            builder.Services.AddScoped<ICurrenciesRepository, CurrenciesRepository>();
            builder.Services.AddScoped<IUsersService, UsersService>();
            builder.Services.AddScoped<IUserContext, UserContext>();
            
            return builder;
        }

        public static void AddGrpcClients(this IHostApplicationBuilder builder)
        {
            builder.Services.AddGrpcClient<UsersGrpc.UsersGrpcClient>(options =>
            {
                options.Address = new Uri("https://identity-api");
            });
        }
    }
}
