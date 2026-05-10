using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.Logout;
using PiggyApp.Mobile.Abstractions.Common.Navigation;
using PiggyApp.Mobile.Popups.Common.Dialog;
using PiggyApp.Mobile.Shells;

namespace PiggyApp.Mobile.ViewModels.MainApp
{
    public partial class HomePageViewModel(
        IMediator mediator,
        IRootPageService navigationService) : ObservableObject
    {
        [ObservableProperty]
        public partial string Message { get; set; } = string.Empty;

        [RelayCommand]
        private async Task LogoutAsync()
        {
            var result = await mediator.Send(new LogoutCommand());
            if (result.IsSuccess)
            {
                navigationService.SetRootPage(new AuthShell());
            }
            else
            {
                Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                        "LogoutAsync Failed",
                        result.ErrorMessage ?? "Unknown error"));
            }
        }
    }
}
