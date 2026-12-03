using System.Net;
using System.Text;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Account;
using PiggyApp.Frontend.Contracts.UserProfile.Currency.Responses;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Responses;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Responses;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Home;
using PiggyApp.Frontend.Presentation.ViewModels.MainApp;
using PiggyApp.Frontend.Presentation.ViewModels.UserProfile.Create;
using PiggyApp.Frontend.Infrastructure.Extensions;

internal static class AuthSettingsChecks
{
    public static async Task<int> RunAsync()
    {
        var passed = 0;
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException(name);
            Console.WriteLine($"PASS {name}");
            passed++;
        }

        using (var fixture = new OnboardingFixture())
        {
            fixture.Boundary.PreferenceFailuresRemaining = 1;
            var viewModel = fixture.CreatePerson();
            await viewModel.LoadCommand.ExecuteAsync(null);
            viewModel.FirstName = "Ala";
            viewModel.LastName = "Nowak";
            viewModel.DateOfBirth = new DateTime(2000, 2, 3);
            viewModel.SelectedCurrency = viewModel.Currencies.Single(currency => currency.Code == "EUR");
            await viewModel.CreateCommand.ExecuteAsync(null);
            Check(fixture.Boundary.PersonWrites == 1 && fixture.Boundary.PreferenceWrites == 1 &&
                  viewModel.IsPersonSaved && !viewModel.HasPreferences && fixture.Navigation.Destinations.Count == 0,
                "Partial onboarding save keeps the person and stays on the page when preferences fail");

            using (var payload = JsonDocument.Parse(fixture.Boundary.LastPreferencesBody!))
            {
                Check(fixture.Boundary.LastPreferencesUri == $"{ContractApi.BaseUrl}/api/user-preferences" &&
                      payload.RootElement.GetProperty("UserId").GetGuid() == fixture.Boundary.UserId &&
                      payload.RootElement.GetProperty("CurrencyCode").GetString() == "EUR" &&
                      payload.RootElement.GetProperty("LanguageCode").GetString() == "pl",
                    "Onboarding sends the selected catalog currency and Polish language to the existing preferences contract");
            }

            var preferenceReadsBeforeRetry = fixture.Boundary.PreferenceReads;
            await viewModel.CreateCommand.ExecuteAsync(null);
            Check(fixture.Boundary.PersonWrites == 1 && fixture.Boundary.PreferenceWrites == 2 &&
                  fixture.Boundary.PreferenceReads > preferenceReadsBeforeRetry && viewModel.HasPreferences &&
                  fixture.Navigation.Destinations.SequenceEqual([typeof(CreateProfileViewModel)]),
                "Retry rechecks preferences, avoids duplicate person creation, and proceeds only after the missing save succeeds");
        }

        using (var fixture = new OnboardingFixture())
        {
            fixture.Boundary.PersonExists = true;
            fixture.Boundary.PreferencesExist = true;
            fixture.Boundary.StoredCurrency = "JPY";
            fixture.Boundary.ProfileExists = true;
            var viewModel = fixture.CreatePerson();
            await viewModel.LoadCommand.ExecuteAsync(null);
            await viewModel.CreateCommand.ExecuteAsync(null);
            Check(viewModel.HasPreferences && fixture.Boundary.PersonWrites == 0 && fixture.Boundary.PreferenceWrites == 0 &&
                  fixture.Boundary.StoredCurrency == "JPY" && fixture.Navigation.Destinations.SequenceEqual([typeof(HomeViewModel)]),
                "Resumed onboarding preserves existing preferences and returns a completed profile to Home");
        }

        using (var fixture = new OnboardingFixture())
        {
            fixture.Boundary.PreferenceFailuresRemaining = 1;
            var viewModel = fixture.CreatePerson();
            await viewModel.LoadCommand.ExecuteAsync(null);
            viewModel.FirstName = "Jan";
            viewModel.LastName = "Nowak";
            viewModel.SelectedCurrency = viewModel.Currencies.Single(currency => currency.Code == "EUR");
            await viewModel.CreateCommand.ExecuteAsync(null);
            // Another session finishes the missing step before this client retries.
            fixture.Boundary.PreferencesExist = true;
            fixture.Boundary.StoredCurrency = "JPY";
            await viewModel.CreateCommand.ExecuteAsync(null);
            Check(fixture.Boundary.PersonWrites == 1 && fixture.Boundary.PreferenceWrites == 1 &&
                  fixture.Boundary.StoredCurrency == "JPY" && viewModel.HasPreferences &&
                  fixture.Navigation.Destinations.SequenceEqual([typeof(CreateProfileViewModel)]),
                "Retry does not overwrite preferences completed by another session after a partial failure");
        }

        using (var fixture = new OnboardingFixture())
        {
            fixture.Boundary.PersonExists = true;
            fixture.Boundary.ProfileExists = true;
            var startup = new AppStartupViewModel(fixture.Mediator, fixture.Navigation, fixture.Shell, fixture.Popups);
            await startup.InitializeAsync();
            Check(fixture.Navigation.Destinations.SequenceEqual([typeof(CreatePersonViewModel)]) &&
                  fixture.Boundary.PreferenceReads == 1 && fixture.Boundary.ProfileReads == 0 &&
                  fixture.Shell.AuthSwitches == 0 && fixture.Boundary.PersonWrites == 0 && fixture.Boundary.PreferenceWrites == 0,
                "Startup resumes a missing preferences step before checking an otherwise existing profile");
        }

        using (var fixture = new OnboardingFixture())
        {
            fixture.Boundary.PersonExists = true;
            fixture.Boundary.PreferencesExist = true;
            fixture.Boundary.ProfileExists = true;
            var startup = new AppStartupViewModel(fixture.Mediator, fixture.Navigation, fixture.Shell, fixture.Popups);
            await startup.InitializeAsync();
            Check(fixture.Navigation.Destinations.SequenceEqual([typeof(HomeViewModel)]) && fixture.Boundary.PreferenceReads == 1 &&
                  fixture.Boundary.PersonWrites == 0 && fixture.Boundary.PreferenceWrites == 0,
                "Startup with complete onboarding enters Home without rewriting preferences");
        }
        return passed;
    }

    private sealed class OnboardingFixture : IDisposable
    {
        private readonly ServiceProvider _provider;
        public OnboardingBoundary Boundary { get; } = new();
        public OnboardingNavigation Navigation { get; } = new();
        public OnboardingPopups Popups { get; } = new();
        public OnboardingShell Shell { get; } = new();
        public IMediator Mediator => _provider.GetRequiredService<IMediator>();

        public OnboardingFixture()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<ISecureStorageService>(new OnboardingSession(Boundary.UserId));
            services.AddApiClients(ContractApi.BaseUrl);
            services.AddApplication();
            services.ConfigureHttpClientDefaults(builder => builder.ConfigurePrimaryHttpMessageHandler(() => Boundary));
            _provider = services.BuildServiceProvider();
        }

        public CreatePersonViewModel CreatePerson() => new(Mediator, Navigation, Popups);
        public void Dispose() => _provider.Dispose();
    }

    private sealed class OnboardingBoundary : HttpMessageHandler
    {
        public Guid UserId { get; } = Guid.NewGuid();
        public bool PersonExists { get; set; }
        public bool PreferencesExist { get; set; }
        public bool ProfileExists { get; set; }
        public string StoredCurrency { get; set; } = "PLN";
        public int PersonWrites { get; private set; }
        public int PreferenceWrites { get; private set; }
        public int PreferenceReads { get; private set; }
        public int ProfileReads { get; private set; }
        public int PreferenceFailuresRemaining { get; set; }
        public string? LastPreferencesBody { get; private set; }
        public string? LastPreferencesUri { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var path = request.RequestUri!.AbsolutePath;
            if (request.Method == HttpMethod.Get && path == "/api/currencies")
                return Json(HttpStatusCode.OK, new CurrencyCatalogResponseDto[]
                {
                    new(1, "PLN", "Polski złoty", "zł", 2),
                    new(2, "EUR", "Euro", "€", 2),
                    new(3, "JPY", "Jen", "¥", 0)
                });
            if (request.Method == HttpMethod.Get && path == $"/api/persons/{UserId}")
                return PersonExists ? Json(HttpStatusCode.OK, Person()) : Problem(HttpStatusCode.NotFound);
            if (request.Method == HttpMethod.Post && path == "/api/persons")
            {
                PersonWrites++;
                if (PersonExists) return Problem(HttpStatusCode.Conflict);
                PersonExists = true;
                return Json(HttpStatusCode.Created, Person());
            }
            if (request.Method == HttpMethod.Get && path == $"/api/user-preferences/{UserId}")
            {
                PreferenceReads++;
                return PreferencesExist ? Json(HttpStatusCode.OK, Preferences()) : Problem(HttpStatusCode.NotFound);
            }
            if (request.Method == HttpMethod.Post && path == "/api/user-preferences")
            {
                PreferenceWrites++;
                LastPreferencesBody = await request.Content!.ReadAsStringAsync(ct);
                LastPreferencesUri = request.RequestUri.AbsoluteUri;
                if (PreferenceFailuresRemaining > 0)
                {
                    PreferenceFailuresRemaining--;
                    return Problem(HttpStatusCode.ServiceUnavailable);
                }
                if (PreferencesExist) return Problem(HttpStatusCode.Conflict);
                using var body = JsonDocument.Parse(LastPreferencesBody);
                StoredCurrency = body.RootElement.GetProperty("CurrencyCode").GetString()!;
                PreferencesExist = true;
                return Json(HttpStatusCode.Created, Preferences());
            }
            if (request.Method == HttpMethod.Get && path == $"/api/profiles/{UserId}")
            {
                ProfileReads++;
                return ProfileExists ? Json(HttpStatusCode.OK, new ProfileResponseDto(UserId, "Test", null)) : Problem(HttpStatusCode.NotFound);
            }
            throw new InvalidOperationException($"Unexpected onboarding request: {request.Method} {path}");
        }

        private PersonResponseDto Person() => new(UserId, "Ala", "Nowak", new DateOnly(2000, 2, 3));
        private UserPreferencesResponseDto Preferences() => new(UserId, new(1, StoredCurrency, StoredCurrency == "JPY" ? 0 : 2), new(1, "pl"));
        private static HttpResponseMessage Problem(HttpStatusCode status) => Json(status, new { Status = (int)status, Detail = status.ToString() });
        private static HttpResponseMessage Json(HttpStatusCode status, object body) => new(status)
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };
    }

    private sealed class OnboardingSession(Guid userId) : ISecureStorageService
    {
        public Task<Guid?> GetUserIdAsync() => Task.FromResult<Guid?>(userId);
        public Task<string?> GetAccessTokenAsync() => Task.FromResult<string?>("onboarding-test-token");
        public Task SaveAuthSessionAsync(AuthResponse response) => Task.CompletedTask;
        public Task<Guid> GetOrCreateDeviceId() => Task.FromResult(Guid.Empty);
        public Task<Guid?> GetDeviceId() => Task.FromResult<Guid?>(Guid.Empty);
        public Task<string?> GetRefreshTokenAsync() => Task.FromResult<string?>(null);
        public Task<DateTimeOffset?> GetAccessTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
        public Task<DateTimeOffset?> GetRefreshTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
        public Task<Guid?> GetSessionIdAsync() => Task.FromResult<Guid?>(null);
        public Task ClearAuthSessionAsync() => Task.CompletedTask;
    }

    private sealed class OnboardingNavigation : INavigationService
    {
        public List<Type> Destinations { get; } = new();
        public Task GoToAsync<TViewModel>() where TViewModel : class { Destinations.Add(typeof(TViewModel)); return Task.CompletedTask; }
        public Task GoToAsync<TViewModel, TParameter>(TParameter parameter) where TViewModel : class { Destinations.Add(typeof(TViewModel)); return Task.CompletedTask; }
        public Task GoToAndClearStackAsync<TViewModel>() where TViewModel : class { Destinations.Add(typeof(TViewModel)); return Task.CompletedTask; }
        public Task GoBackAsync() => Task.CompletedTask;
    }

    private sealed class OnboardingShell : IShellService
    {
        public int AuthSwitches { get; private set; }
        public Task SwitchToAuthShellAsync() { AuthSwitches++; return Task.CompletedTask; }
        public Task SwitchToAppShellAsync() => Task.CompletedTask;
    }

    private sealed class OnboardingPopups : IPopupService
    {
        public Task<TResult?> ShowAsync<TPopupViewModel, TParameter, TResult>(TParameter parameter) where TPopupViewModel : class => Task.FromResult(default(TResult));
        public Task ShowInfoAsync(string title, string message, string buttonText = "OK") => Task.CompletedTask;
        public Task ShowErrorAsync(string title, string message, string buttonText = "OK") => Task.CompletedTask;
        public Task<bool> ShowConfirmAsync(string title, string message, string accept = "OK", string cancel = "Anuluj") => Task.FromResult(true);
    }
}
