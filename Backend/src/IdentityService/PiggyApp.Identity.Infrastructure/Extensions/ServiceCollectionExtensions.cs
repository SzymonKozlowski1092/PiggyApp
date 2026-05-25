using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Identity.Application.Abstractions.Authentication;
using PiggyApp.Identity.Application.Abstractions.Email;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Identity.Infrastructure.Persistence;
using PiggyApp.Identity.Infrastructure.Repository;
using PiggyApp.Identity.Infrastructure.Services.Authentication;
using PiggyApp.Identity.Infrastructure.Services.Email;
using PiggyApp.Identity.Infrastructure.Services.Security;
using System.Security.Cryptography;

namespace PiggyApp.Identity.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
        {
            builder.Services.AddDbContext<IdentityDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("piggyapp-identity")));
            builder.EnrichSqlServerDbContext<IdentityDbContext>();

            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("GmailEmailSettings"));
            builder.Services.Configure<VerificationCodeOptions>(builder.Configuration.GetSection("VerificationCodes"));
            builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
            
            var jwtOptions = (builder.Configuration.GetSection("Jwt")).Get<JwtOptions>() 
                ?? throw new InvalidOperationException("Missing Jwt configuration.");

            var publicRsa = RSA.Create();
            publicRsa.ImportFromPem(jwtOptions.PublicKeyPem);

            var validationKey = new RsaSecurityKey(publicRsa) 
            {
                KeyId = jwtOptions.KeyId
            };

            builder.Services.AddSingleton<SigningCredentials>(_ =>
            {
                var privateRsa = RSA.Create();
                privateRsa.ImportFromPem(jwtOptions.PrivateKeyPem);

                var signingKey = new RsaSecurityKey(privateRsa)
                {
                    KeyId = jwtOptions.KeyId
                };

                return new SigningCredentials(
                    signingKey,
                    SecurityAlgorithms.RsaSha256);
            });

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOptions!.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwtOptions.Audience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = validationKey,

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });
            builder.Services.AddAuthorization();

            RegisterRepositories(builder.Services);

            if (builder.Environment.IsDevelopment())
            {
                builder.Services.AddScoped<IEmailSender, MailpitEmailSender>();
            }
            else
            {
                builder.Services.AddScoped<IEmailSender, GmailEmailSender>();
            }
            
            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
            builder.Services.AddScoped<IVerificationCodeService, VerificationCodeService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
            builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            builder.Services.AddScoped<IAuthTokensConfiguration, AuthTokensConfiguration>();
            builder.Services.AddScoped<IUserContext, UserContext>();

            return builder;
        }

        private static void RegisterRepositories(IServiceCollection services)
        {
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<IVerificationCodesRepository, VerificationCodesRepository>();
            services.AddScoped<ISessionsRepository, SessionsRepository>();
        }
    }
}