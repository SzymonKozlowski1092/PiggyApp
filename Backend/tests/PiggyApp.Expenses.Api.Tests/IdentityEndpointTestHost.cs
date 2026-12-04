using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Infrastructure.Persistence;
using Xunit;
using Program = PiggyApp.Backend.Program;

namespace PiggyApp.Expenses.Api.Tests;

internal static class IdentityEndpointTestHost
{
    public static async Task<WebApplication> StartAsync(
        User user, string password, IInterceptor? interceptor = null, TestCredentialsLock? credentialsLock = null,
        Action<IServiceCollection>? configureServices = null)
    {
        using var rsa = RSA.Create(2048);
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(Program).Assembly.FullName,
            EnvironmentName = Environments.Development,
            Args = []
        });
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:PublicKeyPem"] = rsa.ExportSubjectPublicKeyInfoPem(),
            ["Jwt:PrivateKeyPem"] = rsa.ExportPkcs8PrivateKeyPem(),
            ["Jwt:Issuer"] = "test-issuer",
            ["Jwt:Audience"] = "test-audience",
            ["Jwt:AccessTokenExpirationMinutes"] = "15",
            ["Jwt:RefreshTokenExpirationDays"] = "15",
            ["VerificationCodes:Salt"] = Guid.NewGuid().ToString("N"),
            ["Ocr:Endpoint"] = "https://ocr.example.test/",
            ["Ocr:ApiKey"] = "test-api-key",
            ["ConnectionStrings:PiggyApp"] = "Server=localhost;Database=piggyapp-test;User ID=test;Password=test"
        });
        Program.ConfigureServices(builder);

        var optionsBuilder = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString());
        if (interceptor is not null)
            optionsBuilder.AddInterceptors(interceptor);

        var identityOptions = optionsBuilder.Options;
        builder.Services.Replace(ServiceDescriptor.Scoped(_ => new IdentityDbContext(identityOptions)));
        builder.Services.AddSingleton(credentialsLock ?? new TestCredentialsLock());
        builder.Services.Replace(ServiceDescriptor.Scoped<IUnitOfWork, InMemoryUnitOfWork>());
        configureServices?.Invoke(builder.Services);

        var app = builder.Build();
        try
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            await dbContext.Database.EnsureCreatedAsync();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
            user.PasswordHash = hasher.Hash(user, password);
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            Program.ConfigureApplication(app);
            await app.StartAsync();
            return app;
        }
        catch
        {
            await app.DisposeAsync();
            throw;
        }
    }

    public static HttpClient CreateClient(WebApplication app) => new()
    {
        BaseAddress = new Uri(Assert.Single(app.Urls)),
        Timeout = TimeSpan.FromSeconds(15)
    };

    private sealed class InMemoryUnitOfWork(IdentityDbContext dbContext, TestCredentialsLock credentialsLock) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            dbContext.SaveChangesAsync(cancellationToken);

        public Task<T> ExecuteForUserAsync<T>(Guid userId, Func<CancellationToken, Task<T>> operation,
            CancellationToken cancellationToken) => credentialsLock.ExecuteAsync(userId, operation, cancellationToken);
    }

    internal sealed class TestCredentialsLock
    {
        private readonly ConcurrentDictionary<Guid, SemaphoreSlim> _locks = new();
        private readonly TaskCompletionSource _queued = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task WaitUntilQueuedAsync() => _queued.Task.WaitAsync(TimeSpan.FromSeconds(10));

        public async Task<T> ExecuteAsync<T>(Guid userId, Func<CancellationToken, Task<T>> operation,
            CancellationToken cancellationToken)
        {
            var userLock = _locks.GetOrAdd(userId, _ => new SemaphoreSlim(1, 1));
            if (!await userLock.WaitAsync(0, cancellationToken))
            {
                _queued.TrySetResult();
                await userLock.WaitAsync(cancellationToken);
            }

            try
            {
                return await operation(cancellationToken);
            }
            finally
            {
                userLock.Release();
            }
        }
    }
}
