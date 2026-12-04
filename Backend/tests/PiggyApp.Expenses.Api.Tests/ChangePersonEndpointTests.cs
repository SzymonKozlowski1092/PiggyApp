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
using PiggyApp.UserProfile.Application.Persons.Dtos.Responses;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;
using Xunit;
using static PiggyApp.Expenses.Api.Tests.IdentityEndpointTestHost;

namespace PiggyApp.Expenses.Api.Tests;

public sealed class ChangePersonEndpointTests
{
    private const string Path = "/api/persons/change";
    private static readonly DateOnly OriginalDateOfBirth = new(1990, 5, 6);
    private static readonly DateOnly UpdatedDateOfBirth = new(1991, 7, 8);

    [Fact]
    public async Task ChangePerson_UpdatesEachSuppliedFieldAndPreservesOmittedFields()
    {
        var user = CreateUser();
        await using var app = await StartHostAsync(user, CreatePerson(user.Id));
        using var client = CreateClient(app);
        Authenticate(app, client, user);

        var afterFirstName = new PersonResponseDto(user.Id, "Łukasz", "Kowalski", OriginalDateOfBirth);
        await AssertChangeAsync(client, new { firstName = "Łukasz" }, afterFirstName);
        Assert.Equal(afterFirstName, ReadPerson(app, user.Id));

        var afterLastName = afterFirstName with { LastName = "Nowak" };
        await AssertChangeAsync(client, new { lastName = "Nowak" }, afterLastName);
        Assert.Equal(afterLastName, ReadPerson(app, user.Id));

        var afterDateOfBirth = afterLastName with { DateOfBirth = UpdatedDateOfBirth };
        await AssertChangeAsync(client, new { dateOfBirth = UpdatedDateOfBirth }, afterDateOfBirth);
        Assert.Equal(afterDateOfBirth, ReadPerson(app, user.Id));
    }

    [Fact]
    public async Task ChangePerson_UpdatesAllFieldsForTheAuthenticatedUser()
    {
        var user = CreateUser();
        var otherPerson = CreatePerson(Guid.NewGuid());
        await using var app = await StartHostAsync(user, CreatePerson(user.Id), otherPerson);
        using var client = CreateClient(app);
        Authenticate(app, client, user);

        var expected = new PersonResponseDto(user.Id, "Ewa", "Nowak", UpdatedDateOfBirth);
        await AssertChangeAsync(client, new { firstName = "Ewa", lastName = "Nowak", dateOfBirth = UpdatedDateOfBirth }, expected);

        Assert.Equal(expected, ReadPerson(app, user.Id));
        Assert.Equal(ToResponse(otherPerson), ReadPerson(app, otherPerson.UserId));
    }

    [Fact]
    public async Task ChangePerson_LeavesThePersonUnchangedWhenNoFieldsHaveValues()
    {
        var user = CreateUser();
        var original = CreatePerson(user.Id);
        await using var app = await StartHostAsync(user, original);
        using var client = CreateClient(app);
        Authenticate(app, client, user);

        var expected = ToResponse(original);
        await AssertChangeAsync(client, new { }, expected);
        await AssertChangeAsync(client, new { firstName = (string?)null, lastName = (string?)null, dateOfBirth = (DateOnly?)null }, expected);
        Assert.Equal(expected, ReadPerson(app, user.Id));
    }

    [Fact]
    public async Task ChangePerson_RejectsInvalidInputWithoutPersistingOtherFields()
    {
        var user = CreateUser();
        var original = CreatePerson(user.Id);
        await using var app = await StartHostAsync(user, original);
        using var client = CreateClient(app);
        Authenticate(app, client, user);

        using var invalidDate = await client.PatchAsJsonAsync(Path, new { firstName = "Ewa", dateOfBirth = DateOnly.MaxValue });
        using var invalidName = await client.PatchAsJsonAsync(Path, new { lastName = "Nowak1", dateOfBirth = UpdatedDateOfBirth });

        Assert.Equal(HttpStatusCode.BadRequest, invalidDate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidName.StatusCode);
        Assert.Equal(ToResponse(original), ReadPerson(app, user.Id));
    }

    [Fact]
    public async Task ChangePerson_RequiresAuthenticationAndAnExistingPerson()
    {
        var user = CreateUser();
        await using var app = await StartHostAsync(user);
        using var client = CreateClient(app);

        using var anonymous = await client.PatchAsJsonAsync(Path, new { firstName = "Ewa" });
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);

        Authenticate(app, client, user);
        using var missingPerson = await client.PatchAsJsonAsync(Path, new { firstName = "Ewa" });
        Assert.Equal(HttpStatusCode.NotFound, missingPerson.StatusCode);
    }

    private static User CreateUser() => new()
    {
        Id = Guid.NewGuid(),
        Email = "change-person@example.test",
        Status = AccountStatus.Active
    };

    private static Person CreatePerson(Guid userId) =>
        Person.Create(userId, "Jan", "Kowalski", OriginalDateOfBirth).Value!;

    private static Task<WebApplication> StartHostAsync(User user, params Person[] persons) =>
        StartAsync(user, "Current-Test-Password1", configureServices: services =>
        {
            services.AddSingleton(new PersonStore(persons));
            services.AddScoped<TestPersonPersistence>();
            services.Replace(ServiceDescriptor.Scoped<IPersonsRepository>(provider =>
                provider.GetRequiredService<TestPersonPersistence>()));
            services.Replace(ServiceDescriptor.Scoped<IUnitOfWork>(provider =>
                provider.GetRequiredService<TestPersonPersistence>()));
        });

    private static void Authenticate(WebApplication app, HttpClient client, User user)
    {
        using var scope = app.Services.CreateScope();
        var tokenService = scope.ServiceProvider.GetRequiredService<IJwtTokenService>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenService.GenerateAccessToken(user));
    }

    private static async Task AssertChangeAsync(HttpClient client, object body, PersonResponseDto expected)
    {
        using var response = await client.PatchAsJsonAsync(Path, body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, await response.Content.ReadFromJsonAsync<PersonResponseDto>());
    }

    private static PersonResponseDto? ReadPerson(WebApplication app, Guid userId) =>
        app.Services.GetRequiredService<PersonStore>().Find(userId);

    private static PersonResponseDto ToResponse(Person person) =>
        new(person.UserId, person.FullName.FirstName, person.FullName.LastName, person.DateOfBirth.Value);

    private sealed class PersonStore(Person[] persons)
    {
        private readonly Dictionary<Guid, PersonResponseDto> _saved = persons.ToDictionary(person => person.UserId, ToResponse);

        public PersonResponseDto? Find(Guid userId) => _saved.GetValueOrDefault(userId);

        public void Save(Person person) => _saved[person.UserId] = ToResponse(person);
    }

    private sealed class TestPersonPersistence(PersonStore store) : IPersonsRepository, IUnitOfWork
    {
        private Person? _tracked;

        public Task<Person?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var saved = store.Find(id);
            _tracked = saved is null ? null : Person.Create(id, saved.FirstName, saved.LastName, saved.DateOfBirth).Value;
            return Task.FromResult(_tracked);
        }

        public Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct = default) =>
            Task.FromResult(store.Find(id) is not null);

        public Task CreateAsync(Person person, CancellationToken ct = default)
        {
            _tracked = person;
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
