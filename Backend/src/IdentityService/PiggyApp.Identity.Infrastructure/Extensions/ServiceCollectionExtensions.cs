using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using PiggyApp.Identity.Application.Abstractions;
using PiggyApp.Identity.Application.Abstractions.Authentication;
using PiggyApp.Identity.Application.Abstractions.Email;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Identity.Infrastructure.Persistence;
using PiggyApp.Identity.Infrastructure.Repository;
using PiggyApp.Identity.Infrastructure.Services;
using PiggyApp.Identity.Infrastructure.Services.Authentication;
using PiggyApp.Identity.Infrastructure.Services.Email;
using PiggyApp.Identity.Infrastructure.Services.Security;
using System.Security.Cryptography;

namespace PiggyApp.Identity.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
        {
            var connectionString = configuration.GetConnectionString("PiggyAppDb");

            services.AddDbContext<IdentityDbContext>(options =>
                options.UseSqlServer(
                        connectionString));

            services.Configure<EmailSettings>(configuration.GetSection("GmailEmailSettings"));
            services.Configure<VerificationCodeOptions>(configuration.GetSection("VerificationCodes"));
            services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
            
            var jwtOptions = (configuration.GetSection("Jwt")).Get<JwtOptions>();
            
            var rsa = RSA.Create();
            rsa.ImportFromPem(File.ReadAllText(jwtOptions!.PublicKeyPath).ToCharArray());

            var key = new RsaSecurityKey(rsa);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOptions!.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwtOptions.Audience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = key,

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });
            services.AddAuthorization();

            RegisterRepositories(services);

            if (environment.IsDevelopment())
            {
                services.AddScoped<IEmailSender, MailpitEmailSender>();
            }
            else
            {
                services.AddScoped<IEmailSender, GmailEmailSender>();
            }
            
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            services.AddScoped<IPasswordHasherService, PasswordHasherService>();
            services.AddScoped<IVerificationCodeService, VerificationCodeService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IDateTimeProvider, DateTimeProvider>();
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            services.AddScoped<IAuthTokensConfiguration, AuthTokensConfiguration>();
            services.AddScoped<IUserContext, UserContext>();
        }

        private static void RegisterRepositories(IServiceCollection services)
        {
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<IVerificationCodesRepository, VerificationCodesRepository>();
            services.AddScoped<ISessionsRepository, SessionsRepository>();
        }
    }
}