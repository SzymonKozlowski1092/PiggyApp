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
            var isProfileAlreadyCreated = await mediator.Send(new GetLoggedInUserProfileQuery());
            if (isProfileAlreadyCreated.IsSuccess) 
            {
                await popupService.ShowErrorAsync(
                    "Błąd",
                    "Nie możesz uzupełnić tego formularza jeszcze raz, ale skoro to zrobiłeś to udało ci się znaleźć nasz błąd, :o\nPo prostu idźmy dalej ;)");
                await navigationService.GoToAsync<HomeViewModel>();
                return;
            }

            if (string.IsNullOrWhiteSpace(Username))
            {
                await popupService.ShowErrorAsync(
                    "Błąd",
                    "Nazwa użytkownika nie może być pusta.");
                return;
            }

            var result = await mediator.Send(new CreateProfileCommand(Username, AvatarUrl));
            if (!result.IsSuccess) 
            {
                await popupService.ShowErrorAsync(
                    "Coś poszło nie tak :/",
                    "Z jakiegoś powodu nie możesz tego teraz zrobić, ale spróbuj za chwilę, napewno się uda ;)");
                return;
            }

            await popupService.ShowInfoAsync(
                "Sukces!",
                "Wygląda na to, że to już wszystko. Od teraz możesz korzystać ze wszystkiego co oferujemy, ale nie bój się, nie ma tego za dużo ;)");
            await navigationService.GoToAsync<HomeViewModel>();
        }
    }
}
