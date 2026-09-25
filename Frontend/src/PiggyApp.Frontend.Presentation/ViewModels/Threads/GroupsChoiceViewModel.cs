using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Threads;

public partial class GroupsChoiceViewModel(IPopupController<ContactCreationAction> popupController) : ObservableObject
{
    [RelayCommand] private Task EnterCodeAsync() => popupController.CloseAsync(ContactCreationAction.EnterCode);
    [RelayCommand] private Task CreateAsync() => popupController.CloseAsync(ContactCreationAction.CreatePlaceholder);
    [RelayCommand] private Task CancelAsync() => popupController.CloseAsync(ContactCreationAction.Cancel);
}

