using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Threads;

public partial class ContactsChoiceViewModel(IPopupController<ContactCreationAction> popupController) : ObservableObject
{
    [RelayCommand] private Task EnterCodeAsync() => popupController.CloseAsync(ContactCreationAction.EnterCode);
    [RelayCommand] private Task GenerateCodeAsync() => popupController.CloseAsync(ContactCreationAction.GenerateCode);
    [RelayCommand] private Task CreatePlaceholderAsync() => popupController.CloseAsync(ContactCreationAction.CreatePlaceholder);
    [RelayCommand] private Task CancelAsync() => popupController.CloseAsync(ContactCreationAction.Cancel);
}
