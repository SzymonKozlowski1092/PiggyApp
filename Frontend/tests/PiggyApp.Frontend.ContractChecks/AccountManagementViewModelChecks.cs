using System.Net;
using System.Text.Json;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.Abstractions.Preferences;
using PiggyApp.Frontend.Presentation.ViewModels.Auth;
using PiggyApp.Frontend.Presentation.ViewModels.Settings;
using static AccountManagementChecks;

internal static class AccountManagementViewModelChecks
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

        await CheckPasswordResetAsync(Check);
        await CheckSettingsAsync(Check);
        await CheckEmailChangeAsync(Check);
        return passed;
    }

    private static async Task CheckPasswordResetAsync(Action<bool, string> check)
    {
        using var fixture = new Fixture();
        var ui = new TestUi();
        var login = new LoginViewModel(fixture.Mediator, ui, ui, ui) { Login = "  account@example.test  " };
        await login.ForgotPasswordCommand.ExecuteAsync(null);
        check(ui.Destination == typeof(PasswordResetViewModel) && ui.Parameter is "account@example.test",
            "Login opens the reset flow and forwards the entered email");

        var reset = new PasswordResetViewModel(fixture.Mediator, ui, ui);
        await reset.Initialize("invalid-email");
        await reset.SendCodeCommand.ExecuteAsync(null);
        check(ui.Errors.Count == 1 && fixture.Boundary.Requests.Count == 0 && !reset.IsConfirmationStep && !reset.IsBusy,
            "Reset rejects an invalid email before submitting and stays on the first step");

        reset.Email = "  account@example.test  ";
        await reset.SendCodeCommand.ExecuteAsync(null);
        check(reset.IsConfirmationStep && reset.Email == "account@example.test" && fixture.Boundary.Requests.Count == 1,
            "Reset proceeds to code confirmation after a successful send");

        reset.Code = "１２３４５６";
        reset.NewPassword = "new-password";
        reset.RepeatNewPassword = "different-password";
        await reset.ConfirmResetCommand.ExecuteAsync(null);
        reset.Code = "012345";
        await reset.ConfirmResetCommand.ExecuteAsync(null);
        check(ui.Errors.Count == 3 && fixture.Boundary.Requests.Count == 1,
            "Reset rejects non-ASCII digits and mismatched passwords without sending a confirmation");

        reset.RepeatNewPassword = reset.NewPassword;
        fixture.Boundary.Respond = _ => Problem(HttpStatusCode.BadRequest, "The password reset code is invalid or expired.");
        await reset.ConfirmResetCommand.ExecuteAsync(null);
        check(ui.Errors.Last().Contains("wygasł", StringComparison.OrdinalIgnoreCase) && reset.IsConfirmationStep && !reset.IsBusy,
            "An expired code is explained and the reset form remains usable");

        fixture.Boundary.Respond = _ => NoContent();
        await reset.ConfirmResetCommand.ExecuteAsync(null);
        check(ui.Destination == typeof(LoginViewModel) && ui.ClearedStack &&
              reset.Code.Length == 0 && reset.NewPassword.Length == 0 && reset.RepeatNewPassword.Length == 0,
            "Successful reset clears the form and takes the user back to Login");
    }

    private static async Task CheckSettingsAsync(Action<bool, string> check)
    {
        using var fixture = new Fixture();
        var ui = new TestUi();
        var settings = new SettingsViewModel(fixture.Mediator, ui, ui, ui, ui, fixture.Storage)
        {
            Username = "Ala",
            FirstName = "Alicja",
            LastName = "Nowak",
            DateOfBirth = "03.02.1999"
        };

        await settings.OpenSectionCommand.ExecuteAsync("change-person");
        settings.EditedFirstName = "Ala2";
        await settings.SavePersonalDataCommand.ExecuteAsync(null);
        settings.EditedFirstName = "Ala";
        settings.EditedDateOfBirth = "31.02.1999";
        await settings.SavePersonalDataCommand.ExecuteAsync(null);
        check(ui.Errors.Count == 2 && fixture.Boundary.Requests.Count == 0 && settings.IsChangingPerson,
            "Settings blocks invalid names and dates without losing the personal-data form");

        settings.EditedDateOfBirth = "03.02.1999";
        fixture.Boundary.Respond = _ => Json(HttpStatusCode.OK, new
        {
            userId = Guid.NewGuid(), firstName = "Ala", lastName = "Nowak", dateOfBirth = new DateOnly(1999, 2, 3)
        });
        await settings.SavePersonalDataCommand.ExecuteAsync(null);
        using (var body = JsonDocument.Parse(fixture.Boundary.Requests.Single().Body!))
        {
            check(body.RootElement.EnumerateObject().Count() == 1 &&
                  body.RootElement.GetProperty("firstName").GetString() == "Ala" && settings.FirstName == "Ala" && settings.IsAccount,
                "The personal-data editor sends only the changed field and shows the saved server data");
        }

        await settings.OpenSectionCommand.ExecuteAsync("change-username");
        settings.EditedUsername = " x ";
        await settings.SaveUsernameCommand.ExecuteAsync(null);
        check(ui.Errors.Count == 3 && fixture.Boundary.Requests.Count == 1,
            "The username editor validates trimmed length before making a request");

        settings.EditedUsername = " AlaNow ";
        fixture.Boundary.Respond = _ => Problem(HttpStatusCode.Conflict);
        await settings.SaveUsernameCommand.ExecuteAsync(null);
        check(settings.IsChangingUsername && settings.Username == "Ala" && ui.Errors.Last().Contains("zajęta"),
            "A username conflict keeps the editor open with the current profile intact");
        fixture.Boundary.Respond = _ => Json(HttpStatusCode.OK, new { userId = Guid.NewGuid(), username = "AlaNow" });
        await settings.SaveUsernameCommand.ExecuteAsync(null);
        check(settings.Username == "AlaNow" && settings.IsOverview,
            "A successful username edit updates the visible account name");

        await settings.OpenSectionCommand.ExecuteAsync("change-password");
        settings.CurrentPassword = "old-password";
        settings.NewPassword = "new-password";
        settings.RepeatNewPassword = "different-password";
        var requestsBeforePassword = fixture.Boundary.Requests.Count;
        await settings.ChangePasswordCommand.ExecuteAsync(null);
        check(fixture.Boundary.Requests.Count == requestsBeforePassword && settings.IsChangingPassword,
            "Settings blocks mismatched password confirmation before making a request");

        settings.RepeatNewPassword = settings.NewPassword;
        fixture.Boundary.Respond = _ => Problem(HttpStatusCode.Forbidden, "Wrong password");
        await settings.ChangePasswordCommand.ExecuteAsync(null);
        check(ui.AuthSwitches == 0 && ui.Errors.Last().Contains("Obecne hasło"),
            "A wrong current password shows the backend rejection and stays signed in");
        fixture.Boundary.Respond = _ => NoContent();
        await settings.ChangePasswordCommand.ExecuteAsync(null);
        check(ui.AuthSwitches == 1 && fixture.Storage.Session is null && settings.CurrentPassword.Length == 0 &&
              settings.NewPassword.Length == 0 && settings.RepeatNewPassword.Length == 0 && !settings.IsSaving,
            "Changing the password clears the form and local session and opens Login");

        using var logoutFixture = new Fixture();
        var logoutUi = new TestUi();
        var logoutSettings = new SettingsViewModel(logoutFixture.Mediator, logoutUi, logoutUi, logoutUi, logoutUi, logoutFixture.Storage);
        await logoutSettings.LogoutAllDevicesCommand.ExecuteAsync(null);
        check(logoutFixture.Boundary.Requests.Count == 0 && logoutUi.AuthSwitches == 0,
            "Cancelling logout-all preserves the session and sends no request");

        logoutUi.Confirm = true;
        await logoutSettings.LogoutAllDevicesCommand.ExecuteAsync(null);
        check(logoutFixture.Storage.Session is null && logoutUi.AuthSwitches == 1 && !logoutSettings.IsSaving,
            "Confirmed logout-all takes the user to Login after clearing the session");

        using var expiredFixture = new Fixture();
        var expiredUi = new TestUi();
        var expiredSettings = new SettingsViewModel(expiredFixture.Mediator, expiredUi, expiredUi, expiredUi, expiredUi, expiredFixture.Storage);
        expiredFixture.Boundary.Respond = _ => Problem(HttpStatusCode.Unauthorized);
        await expiredSettings.OpenSectionCommand.ExecuteAsync("change-username");
        expiredSettings.EditedUsername = "AlaNow";
        await expiredSettings.SaveUsernameCommand.ExecuteAsync(null);
        check(expiredUi.Confirmations == 1 && expiredUi.AuthSwitches == 0 && expiredFixture.Storage.Session is not null,
            "After an unrecovered 401, declining re-login lets the user retry with the stored session");

        expiredUi.Confirm = true;
        await expiredSettings.SaveUsernameCommand.ExecuteAsync(null);
        check(expiredUi.AuthSwitches == 1 && expiredFixture.Storage.Session is null,
            "Accepting the re-login prompt clears the local session and opens Login");
    }

    private static async Task CheckEmailChangeAsync(Action<bool, string> check)
    {
        using var fixture = new Fixture();
        var ui = new TestUi();
        const string currentEmail = "account@example.test";
        const string newEmail = "new@example.test";
        const string savedEmail = "New@example.test";
        var settings = new SettingsViewModel(fixture.Mediator, ui, ui, ui, ui, fixture.Storage) { Email = currentEmail };

        await settings.OpenSectionCommand.ExecuteAsync("change-email");
        settings.NewEmail = "not-an-address";
        await settings.SendEmailChangeCodeCommand.ExecuteAsync(null);
        settings.NewEmail = " ACCOUNT@example.test ";
        await settings.SendEmailChangeCodeCommand.ExecuteAsync(null);
        check(settings.IsEmailAddressStep && ui.Errors.Count == 2 && fixture.Boundary.Requests.Count == 0,
            "Settings rejects invalid and unchanged email addresses before sending a code");

        settings.NewEmail = $"  {newEmail}  ";
        fixture.Boundary.Respond = _ => Problem(HttpStatusCode.Conflict);
        await settings.SendEmailChangeCodeCommand.ExecuteAsync(null);
        check(settings.IsEmailAddressStep && settings.Email == currentEmail && ui.Errors.Last().Contains("jest już używany"),
            "An address conflict leaves the account and email form unchanged");

        fixture.Boundary.Respond = _ => NoContent();
        await settings.SendEmailChangeCodeCommand.ExecuteAsync(null);
        using (var sendBody = JsonDocument.Parse(fixture.Boundary.Requests.Last().Body!))
        {
            check(settings.IsEmailConfirmationStep && settings.PendingEmail == newEmail && settings.Email == currentEmail &&
                  sendBody.RootElement.GetProperty("newEmail").GetString() == newEmail,
                "Sending targets the trimmed new address and keeps the existing account email until confirmation");
        }

        settings.EmailChangeCode = "１２３４５６";
        var requestsBeforeConfirm = fixture.Boundary.Requests.Count;
        await settings.ConfirmEmailChangeCommand.ExecuteAsync(null);
        check(settings.IsEmailConfirmationStep && fixture.Boundary.Requests.Count == requestsBeforeConfirm,
            "Settings rejects a code with non-ASCII digits before submitting it");

        settings.EmailChangeCode = "012345";
        fixture.Boundary.Respond = _ => Problem(HttpStatusCode.BadRequest);
        await settings.ConfirmEmailChangeCommand.ExecuteAsync(null);
        check(settings.IsEmailConfirmationStep && settings.Email == currentEmail && ui.Errors.Last().Contains("wygasł"),
            "A rejected code leaves the confirmation form available for retry");

        settings.EditNewEmailCommand.Execute(null);
        check(settings.IsEmailAddressStep && string.IsNullOrEmpty(settings.PendingEmail) && settings.EmailChangeCode.Length == 0,
            "Editing the address clears the previous confirmation code");

        settings.NewEmail = newEmail;
        fixture.Boundary.Respond = request => request.Method == HttpMethod.Get
            ? Json(HttpStatusCode.OK, new { id = Guid.NewGuid(), email = savedEmail, status = 1 })
            : NoContent();
        await settings.SendEmailChangeCodeCommand.ExecuteAsync(null);
        settings.EmailChangeCode = "023456";
        await settings.ConfirmEmailChangeCommand.ExecuteAsync(null);
        check(settings.IsAccount && settings.Email == savedEmail && fixture.Boundary.Requests.Last().Method == HttpMethod.Get &&
              fixture.Storage.Session is not null && ui.AuthSwitches == 0 &&
              settings.NewEmail.Length == 0 && settings.EmailChangeCode.Length == 0,
            "Confirmation reloads the saved account address, clears the form and keeps the user signed in");

        await settings.OpenSectionCommand.ExecuteAsync("change-email");
        settings.NewEmail = "another@example.test";
        fixture.Boundary.Respond = request => request.Method == HttpMethod.Get
            ? Problem(HttpStatusCode.ServiceUnavailable)
            : NoContent();
        await settings.SendEmailChangeCodeCommand.ExecuteAsync(null);
        settings.EmailChangeCode = "034567";
        await settings.ConfirmEmailChangeCommand.ExecuteAsync(null);
        var requestsAfterConfirm = fixture.Boundary.Requests.Count;
        await settings.ConfirmEmailChangeCommand.ExecuteAsync(null);
        check(settings.IsAccount && settings.Email == savedEmail && fixture.Boundary.Requests.Count == requestsAfterConfirm,
            "A failed reload after confirmation leaves account refresh available without repeating the committed change");
    }

    private sealed class TestUi : INavigationService, IPopupService, IShellService, IThemePreferenceService
    {
        public readonly List<string> Errors = [];
        public Type? Destination { get; private set; }
        public object? Parameter { get; private set; }
        public int AuthSwitches { get; private set; }
        public bool ClearedStack { get; private set; }
        public bool Confirm { get; set; }
        public int Confirmations { get; private set; }
        public bool IsDarkMode { get; set; }

        public Task GoToAsync<TViewModel>() where TViewModel : class
        {
            Destination = typeof(TViewModel);
            return Task.CompletedTask;
        }
        public Task GoToAsync<TViewModel, TParameter>(TParameter parameter) where TViewModel : class
        {
            Parameter = parameter;
            return GoToAsync<TViewModel>();
        }
        public Task GoToAndClearStackAsync<TViewModel>() where TViewModel : class
        {
            ClearedStack = true;
            return GoToAsync<TViewModel>();
        }
        public Task GoBackAsync() => Task.CompletedTask;
        public Task SwitchToAuthShellAsync() { AuthSwitches++; return Task.CompletedTask; }
        public Task SwitchToAppShellAsync() => Task.CompletedTask;
        public Task<TResult?> ShowAsync<TPopupViewModel, TParameter, TResult>(TParameter parameter) where TPopupViewModel : class
            => Task.FromResult(default(TResult));
        public Task ShowInfoAsync(string title, string message, string buttonText = "OK") => Task.CompletedTask;
        public Task ShowErrorAsync(string title, string message, string buttonText = "OK")
        {
            Errors.Add(message);
            return Task.CompletedTask;
        }
        public Task<bool> ShowConfirmAsync(string title, string message, string accept = "OK", string cancel = "Anuluj")
        {
            Confirmations++;
            return Task.FromResult(Confirm);
        }
    }
}
