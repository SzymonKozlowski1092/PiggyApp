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
        private static IEnumerable<Currency> GetDefaultCurrencies() =>
            new List<Currency>
            {
                new Currency { Name = "Polish złoty", Code = "PLN", Symbol = "zł" },
                new Currency { Name = "US Dollar", Code = "USD", Symbol = "$" },
                new Currency { Name = "Euro", Code = "EUR", Symbol = "€" },
                new Currency { Name = "British Pound", Code = "GBP", Symbol = "£" },
                new Currency { Name = "Japanese Yen", Code = "JPY", Symbol = "¥" },
            };

        private static IEnumerable<Language> GetDefaultLanguages() =>
            new List<Language>
            {
                new Language { Name = "Polish", Code = "pl" }
            };

        private static IEnumerable<VerificationCodeType> GetDefaultVerificationCodeTypes() =>
            new List<VerificationCodeType>
            {
                new VerificationCodeType { Name = "EmailConfirmation", MaxAttempts = 3 },
            };

        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
        {
            var connectionString = configuration.GetConnectionString("PiggyAppDb");

            services.AddDbContext<PiggyAppDbContext>(options =>
                options.UseSqlServer(
                        connectionString)
                    .UseSeeding((dbContext, _) =>
                    {
                        var db = dbContext as PiggyAppDbContext;
                        if (db is null) return;

                        var existingCurrencyCodes = db.Currencies
                            .Select(x => x.Code)
                            .ToHashSet();
                        var missingCurrencies = GetDefaultCurrencies()
                            .Where(c => !existingCurrencyCodes.Contains(c.Code))
                            .ToList();
                        if (missingCurrencies.Count > 0)
                            db.Currencies.AddRange(missingCurrencies);

                        var existingLanguageCodes = db.Languages
                            .Select(x => x.Code)
                            .ToHashSet();
                        var missingLanguages = GetDefaultLanguages()
                            .Where(l => !existingLanguageCodes.Contains(l.Code))
                            .ToList();
                        if(missingLanguages.Count > 0) 
                            db.Languages.AddRange(missingLanguages);

                        var existingVerificationCodeTypeNames = db.VerificationCodeTypes
                            .Select(v => v.Name)
                            .ToHashSet();
                        var missingVerificationCodeTypes = GetDefaultVerificationCodeTypes()
                            .Where(v => !existingVerificationCodeTypeNames.Contains(v.Name))
                            .ToList();
                        if(missingVerificationCodeTypes.Count > 0)
                            db.VerificationCodeTypes.AddRange(missingVerificationCodeTypes);

                        if (missingLanguages.Count > 0 || missingCurrencies.Count > 0)
                            db.SaveChanges();
                    })
                    .UseAsyncSeeding(async (dbContext, _, ct) =>
                    {
                        var db = dbContext as PiggyAppDbContext;
                        if(db is null) return;

                        var existingCurrencyCodes = await db.Currencies
                            .Select(c => c.Code)
                            .ToListAsync(ct);
                        var missingCurrencies = GetDefaultCurrencies()
                            .Where(c => !existingCurrencyCodes.Contains(c.Code))
                            .ToList();
                        if (missingCurrencies.Count > 0)
                            await db.Currencies.AddRangeAsync(missingCurrencies, ct);

                        var existingLanguageCodes = await db.Languages
                            .Select(l => l.Code)
                            .ToListAsync(ct);
                        var missingLanguages = GetDefaultLanguages()
                            .Where(l => !existingLanguageCodes.Contains(l.Code))
                            .ToList();
                        if (missingLanguages.Count > 0)
                            await db.Languages.AddRangeAsync(missingLanguages, ct);

                        var existingVerificationCodeTypeNames = await db.VerificationCodeTypes
                            .Select(v => v.Name)
                            .ToListAsync(ct);
                        var missingVerificationCodeTypes = GetDefaultVerificationCodeTypes()
                            .Where(v => !existingVerificationCodeTypeNames.Contains(v.Name))
                            .ToList();
                        if (missingVerificationCodeTypes.Count > 0)
                            await db.VerificationCodeTypes.AddRangeAsync(missingVerificationCodeTypes, ct);

                        if (missingCurrencies.Count > 0 || missingLanguages.Count > 0)
                            await db.SaveChangesAsync(ct);
                    }));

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
            services.AddScoped<IPersonsRepository, PersonsRepository>();
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<IUserProfilesRepository, UserProfilesRepository>();
            services.AddScoped<IUserPreferencesRepository, UserPreferencesRepository>();
            services.AddScoped<IVerificationCodesRepository, VerificationCodesRepository>();
            services.AddScoped<ISessionsRepository, SessionsRepository>();
        }
    }
}