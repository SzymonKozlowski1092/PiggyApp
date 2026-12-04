using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PiggyApp.Identity.Application.Abstractions.Authentication;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.UserProfile.Application.Abstractions.Persistence;
using PiggyApp.UserProfile.Application.Profiles.Dtos.Responses;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;
using Xunit;
using static PiggyApp.Expenses.Api.Tests.IdentityEndpointTestHost;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class ChangeUsernameEndpointTests
{
    private const string Path = "/api/profiles/username";
    private const string AvatarUrl = "https://example.test/avatar.png";

    [Fact]
    public async Task ChangeUsername_PersistsTheNormalizedUsernameForTheAuthenticatedUser()
    {
        var user = CreateUser();
        var profile = Profile.Create(user.Id, "Original", AvatarUrl).Value!;
        var otherProfile = Profile.Create(Guid.NewGuid(), "Someone else").Value!;
        await using var app = await StartHostAsync(user, profile, otherProfile);
        using var client = CreateClient(app);
        Authenticate(app, client, user);

        using var response = await client.PutAsJsonAsync(Path, new { username = "  Updated  ", userId = otherProfile.UserId });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new ProfileResponseDto(user.Id, "Updated"), await response.Content.ReadFromJsonAsync<ProfileResponseDto>());
        var saved = ReadProfile(app, user.Id);
        Assert.Equal("Updated", saved.Username.Value);
        Assert.Equal(AvatarUrl, saved.AvatarUrl?.Value);
        Assert.Equal("Someone else", ReadProfile(app, otherProfile.UserId).Username.Value);
    }

    [Fact]
    public async Task ChangeUsername_RejectsAnInvalidUsername()
    {
        var user = CreateUser();
        await using var app = await StartHostAsync(user, Profile.Create(user.Id, "Original").Value!);
        using var client = CreateClient(app);
        Authenticate(app, client, user);

        using var response = await client.PutAsJsonAsync(Path, new { username = "x" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Original", ReadProfile(app, user.Id).Username.Value);
    }

    [Fact]
    public async Task ChangeUsername_RequiresAuthenticationAndAnExistingProfile()
    {
        var user = CreateUser();
        await using var app = await StartHostAsync(user);
        using var client = CreateClient(app);

        using var anonymous = await client.PutAsJsonAsync(Path, new { username = "Updated" });
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);

        Authenticate(app, client, user);
        using var missingProfile = await client.PutAsJsonAsync(Path, new { username = "Updated" });
        Assert.Equal(HttpStatusCode.NotFound, missingProfile.StatusCode);
    }

    private static User CreateUser() => new()
    {
        Id = Guid.NewGuid(),
        Email = "change-username@example.test",
        Status = AccountStatus.Active
    };

    private static Task<WebApplication> StartHostAsync(User user, params Profile[] profiles) =>
        StartAsync(user, "Current-Test-Password1", configureServices: services =>
        {
            services.AddSingleton(new ProfileStore(profiles));
            services.AddScoped<TestProfilePersistence>();
            services.Replace(ServiceDescriptor.Scoped<IProfilesRepository>(provider =>
                provider.GetRequiredService<TestProfilePersistence>()));
            services.Replace(ServiceDescriptor.Scoped<IUnitOfWork>(provider =>
                provider.GetRequiredService<TestProfilePersistence>()));
        });

    private static void Authenticate(WebApplication app, HttpClient client, User user)
    {
        using var scope = app.Services.CreateScope();
        var tokenService = scope.ServiceProvider.GetRequiredService<IJwtTokenService>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenService.GenerateAccessToken(user));
    }

    private static Profile ReadProfile(WebApplication app, Guid userId)
    {
        var profile = app.Services.GetRequiredService<ProfileStore>().Find(userId);
        Assert.NotNull(profile);
        return profile;
    }

    private sealed class ProfileStore(Profile[] profiles)
    {
        private readonly Dictionary<Guid, Profile> _saved = profiles.ToDictionary(profile => profile.UserId);

        public Profile? Find(Guid userId) => _saved.GetValueOrDefault(userId);
        public void Save(Profile profile) => _saved[profile.UserId] = profile;
    }

    private sealed class TestProfilePersistence(ProfileStore store) : IProfilesRepository, IUnitOfWork
    {
        private Profile? _tracked;

        public Task<Profile?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var saved = store.Find(id);
            _tracked = saved is null ? null : Profile.Create(id, saved.Username.Value, saved.AvatarUrl?.Value).Value;
            return Task.FromResult(_tracked);
        }

        public Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct = default) =>
            Task.FromResult(store.Find(id) is not null);

        public Task CreateAsync(Profile profile, CancellationToken ct = default)
        {
            _tracked = profile;
            return Task.CompletedTask;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (_tracked is null)
                return Task.FromResult(0);

            store.Save(_tracked);
            return Task.FromResult(1);
        }
    }
}
