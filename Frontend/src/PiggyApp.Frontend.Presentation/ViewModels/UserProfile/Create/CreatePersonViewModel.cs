using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.UserProfile.Persons.Commands.CreatePerson;
using PiggyApp.Frontend.Application.UserProfile.Persons.Queries.GetLoggedInPersonQuery;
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
            try
            {
                var isPersonAlreadyCreated = await mediator.Send(new GetLoggedInPersonQuery());
                if(isPersonAlreadyCreated.IsSuccess) 
                {
                    await popupService.ShowErrorAsync(
                        "Błąd", 
                        "Dane osoby są już uzupełnione.");
                    await navigationService.GoToAsync<CreateProfileViewModel>();
                    return;
                }

                if (isPersonAlreadyCreated.Error?.Code != 404)
                {
                    await popupService.ShowErrorAsync(
                        "Nie udało się sprawdzić danych osoby",
                        isPersonAlreadyCreated.Error?.Message ?? "Spróbuj ponownie za chwilę.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(FirstName) ||
                    string.IsNullOrWhiteSpace(LastName)) 
                {
                    await popupService.ShowErrorAsync("Błędy w formularzu", "Imię i nazwisko muszą być uzupełnione.");
                    return;
                }

                if (DateOfBirth.Date > DateTime.Today) 
                {
                    await popupService.ShowErrorAsync("Błędy w formularzu", "Data urodzenia nie może być w przyszłości.");
                    return;
                }

                var result = await mediator.Send(new CreatePersonCommand(FirstName, LastName, DateOnly.FromDateTime(DateOfBirth)));
                if (!result.IsSuccess)
                {
                    await popupService.ShowErrorAsync(
                        "Nie udało się zapisać danych", 
                        result.Error?.Message ?? "Spróbuj ponownie za chwilę.");
                    return;
                }

                await navigationService.GoToAsync<CreateProfileViewModel>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                await popupService.ShowErrorAsync(
                    "Nie udało się zapisać danych",
                    "Wystąpił nieoczekiwany błąd. Spróbuj ponownie za chwilę.");
            }
        }
    }
}
