using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.UserProfile.Persons.Commands.CreatePerson;
using PiggyApp.Frontend.Application.UserProfile.Persons.Queries;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;

namespace PiggyApp.Frontend.Presentation.ViewModels.UserProfile.Create
{
    public partial class CreatePersonViewModel(
        IMediator mediator,
        INavigationService navigationService,
        IPopupService popupService) : ObservableObject
    {
        [ObservableProperty]
        public partial string FirstName { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string LastName { get; set; } = string.Empty;

        [ObservableProperty]
        public partial DateTime DateOfBirth { get; set; } = new DateTime(2000, 1, 1);


        [RelayCommand]
        private async Task CreateAsync()
        {
            var isPersonAlreadyCreated = await mediator.Send(new GetLoggedInPersonQuery());
            if(isPersonAlreadyCreated.IsSuccess) 
            {
                await popupService.ShowErrorAsync(
                    "Błąd", 
                    "Nie możesz uzupełnić tego formularza jeszcze raz, ale skoro to zrobiłeś to udało ci się znaleźć nasz błąd, :o\nPo prostu idźmy dalej ;)");
                await navigationService.GoToAsync<CreateProfileViewModel>();
                return;
            }

            if (string.IsNullOrWhiteSpace(FirstName) ||
                string.IsNullOrWhiteSpace(LastName)) 
            {
                await popupService.ShowErrorAsync("Błędy w formlularzu", "Imię i nazwisko muszą być uzupełnione");
            }

            if (DateOfBirth > DateTime.UtcNow) 
            {
                await popupService.ShowErrorAsync("Błędy w formlularzu", "Data urodzenia nie może być w przyszłości");
            }

            var result = await mediator.Send(new CreatePersonCommand(FirstName, LastName, DateOnly.FromDateTime(DateOfBirth)));
            if (!result.IsSuccess)
            {
                await popupService.ShowErrorAsync(
                    "Coś poszło nie tak :/", 
                    "Z jakiegoś powodu nie możesz tego zrobić teraz, ale spróbuj za chwilę, napewno się uda ;)");
                return;
            }

            await navigationService.GoToAsync<CreateProfileViewModel>();
        }
    }
}
