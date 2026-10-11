using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.Logout;
using PiggyApp.Frontend.Application.UserProfile.Persons.Queries.GetLoggedInPersonQuery;
using PiggyApp.Frontend.Application.UserProfile.Profile.Queries;
using PiggyApp.Frontend.Application.UserProfile.Account.Queries;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.MainApp;
using PiggyApp.Frontend.Presentation.ViewModels.UserProfile.Create;

namespace PiggyApp.Frontend.Presentation.ViewModels.Home
{
    public partial class AppStartupViewModel(
    IMediator mediator,
    INavigationService navigationService,
    IShellService shellService,
    IPopupService popupService)
    {
        private bool _isInitialized;

        public async Task InitializeAsync()
        {
            if (_isInitialized)
                return;

            _isInitialized = true;

            try
            {
                var getUserPersonResult = await mediator.Send(new GetLoggedInPersonQuery());
                if (!getUserPersonResult.IsSuccess)
                {
                    if (getUserPersonResult.Error!.Code == 404) 
                    {
                        await navigationService.GoToAndClearStackAsync<CreatePersonViewModel>();
                        return;
                    }
                    
                    await popupService.ShowErrorAsync(
                        "Błąd", 
                        "Hmmmmm, coś jest bardzo nie tak. Bardzo przepraszmy, było by nam miło jakbyś spróbował za chwilkę");

                    _isInitialized = false;
                    await shellService.SwitchToAuthShellAsync();
                    return;
                }

                // Person creation and preferences creation are separate API writes. Resume the
                // unfinished currency step after a partial success instead of skipping it forever.
                var preferences = await mediator.Send(new GetLoggedInPreferencesQuery());
                if (!preferences.IsSuccess)
                {
                    if (preferences.Error?.Code == 404)
                    {
                        await navigationService.GoToAndClearStackAsync<CreatePersonViewModel>();
                        return;
                    }
                    await popupService.ShowErrorAsync("Nie udało się pobrać preferencji",
                        preferences.Error?.Message ?? "Spróbuj ponownie za chwilę.");
                    _isInitialized = false;
                    await shellService.SwitchToAuthShellAsync();
                    return;
                }

                var getUserProfileResult = await mediator.Send(new GetLoggedInUserProfileQuery());
                if (!getUserProfileResult.IsSuccess) 
                {
                    if(getUserProfileResult.Error!.Code == 404) 
                    {
                        await navigationService.GoToAndClearStackAsync<CreateProfileViewModel>();
                        return;
                    } 

                    await popupService.ShowErrorAsync(
                        "Błąd", 
                        "Hmmmmm, coś jest bardzo nie tak. Bardzo przepraszmy, było by nam miło jakbyś spróbował za chwilkę");

                    await shellService.SwitchToAuthShellAsync();
                    return;
                }

                await navigationService.GoToAndClearStackAsync<HomeViewModel>();
            }
            catch
            {
                await mediator.Send(new LogoutCommand());
                await shellService.SwitchToAuthShellAsync();
                _isInitialized = false;
                await popupService.ShowErrorAsync(
                    "Błąd",
                    "Nie udało się uruchomić aplikacji. Spróbuj ponownie.");
                return;
            }
        }
    }
}
