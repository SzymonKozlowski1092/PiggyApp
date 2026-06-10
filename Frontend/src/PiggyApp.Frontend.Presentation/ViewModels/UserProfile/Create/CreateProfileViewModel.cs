using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.UserProfile.Profile.Commands.CreateProfile;
using PiggyApp.Frontend.Application.UserProfile.Profile.Queries;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.MainApp;

namespace PiggyApp.Frontend.Presentation.ViewModels.UserProfile.Create
{
    public partial class CreateProfileViewModel(
        IMediator mediator,
        IPopupService popupService,
        INavigationService navigationService) : ObservableObject
    {
        [ObservableProperty]
        public partial string Username { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string? AvatarUrl { get; set; }

        [RelayCommand]
        private async Task CreateAsync()
        {
            try
            {
                var isProfileAlreadyCreated = await mediator.Send(new GetLoggedInUserProfileQuery());
                if (isProfileAlreadyCreated.IsSuccess) 
                {
                    await popupService.ShowErrorAsync(
                        "Błąd",
                        "Profil jest już uzupełniony.");
                    await navigationService.GoToAsync<HomeViewModel>();
                    return;
                }

                if (isProfileAlreadyCreated.Error?.Code != 404)
                {
                    await popupService.ShowErrorAsync(
                        "Nie udało się sprawdzić profilu",
                        isProfileAlreadyCreated.Error?.Message ?? "Spróbuj ponownie za chwilę.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Username))
                {
                    await popupService.ShowErrorAsync(
                        "Błędy w formularzu",
                        "Nazwa użytkownika nie może być pusta.");
                    return;
                }

                var result = await mediator.Send(new CreateProfileCommand(Username, AvatarUrl));
                if (!result.IsSuccess) 
                {
                    await popupService.ShowErrorAsync(
                        "Nie udało się utworzyć profilu",
                        result.Error?.Message ?? "Spróbuj ponownie za chwilę.");
                    return;
                }

                await popupService.ShowInfoAsync(
                    "Sukces!",
                    "Profil został utworzony. Możesz korzystać z aplikacji.");
                await navigationService.GoToAsync<HomeViewModel>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                await popupService.ShowErrorAsync(
                    "Nie udało się utworzyć profilu",
                    "Wystąpił nieoczekiwany błąd. Spróbuj ponownie za chwilę.");
            }
        }
    }
}
