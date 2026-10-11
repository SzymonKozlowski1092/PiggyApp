using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;

namespace PiggyApp.Frontend.Presentation.ViewModels.Auth;

public partial class RegistrationCompleteViewModel(INavigationService navigationService) : ObservableObject
{
    [RelayCommand]
    private Task BackToLoginAsync() => navigationService.GoToAndClearStackAsync<LoginViewModel>();
}
