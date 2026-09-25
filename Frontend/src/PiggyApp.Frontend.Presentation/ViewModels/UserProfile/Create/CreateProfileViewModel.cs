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
        [NotifyPropertyChangedFor(nameof(AvatarPreview))]
        public partial string? AvatarUrl { get; set; }

        public string AvatarPreview => IsValidAvatarUrl(AvatarUrl) ? AvatarUrl!.Trim() : "figma_avatar.png";

        private static bool IsValidAvatarUrl(string? url) =>
            Uri.TryCreate(url?.Trim(), UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);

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
                    await navigationService.GoToAndClearStackAsync<HomeViewModel>();
                    return;
                }

                if (isProfileAlreadyCreated.Error?.Code != 404)
                {
                    await popupService.ShowErrorAsync(
                        "Nie udało się sprawdzić profilu",
                        isProfileAlreadyCreated.Error?.Message ?? "Spróbuj ponownie za chwilę.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Username) || Username.Trim().Length is < 2 or > 50)
                {
                    await popupService.ShowErrorAsync(
                        "Błędy w formularzu",
                        "Nazwa użytkownika musi mieć od 2 do 50 znaków.");
                    return;
                }

                if (!string.IsNullOrWhiteSpace(AvatarUrl) && (AvatarUrl.Trim().Length > 300 || !IsValidAvatarUrl(AvatarUrl)))
                {
                    await popupService.ShowErrorAsync("Niepoprawny adres zdjęcia", "Podaj pełny adres HTTP lub HTTPS (do 300 znaków) albo pozostaw pole puste.");
                    return;
                }

                var result = await mediator.Send(new CreateProfileCommand(Username.Trim(), string.IsNullOrWhiteSpace(AvatarUrl) ? null : AvatarUrl.Trim()));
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
                await navigationService.GoToAndClearStackAsync<HomeViewModel>();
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
