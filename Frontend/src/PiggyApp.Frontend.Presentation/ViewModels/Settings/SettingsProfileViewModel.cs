using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;

namespace PiggyApp.Frontend.Presentation.ViewModels.Settings;

public partial class SettingsProfileViewModel(IPopupController<bool> popupController)
    : ObservableObject, IParameterReceiver<string>
{
    [ObservableProperty]
    public partial string Username { get; set; } = string.Empty;

    public Task Initialize(string parameter)
    {
        Username = parameter;
        return Task.CompletedTask;
    }

    [RelayCommand]
    private Task ChangeUsernameAsync() => popupController.CloseAsync(true);

    [RelayCommand]
    private Task CloseAsync() => popupController.CloseAsync(false);
}
