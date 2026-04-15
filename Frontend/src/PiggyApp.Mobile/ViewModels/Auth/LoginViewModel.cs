using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Application.Auth.Commands.Login;
using PiggyApp.Mobile.Abstractions.Common.Navigation;
using PiggyApp.Mobile.Popups.Common.Dialog;

namespace PiggyApp.Mobile.ViewModels.Auth
{
    public partial class LoginViewModel(
        IMediator mediator,
        IRootPageService navigationService) : ObservableObject
    {
        [ObservableProperty]
        public partial string Login { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Password { get; set; } = string.Empty;
        
        [RelayCommand]
        private async Task SignInAsync()
        {
            try
            {
                var result = await mediator.Send(new LoginCommand(Login, Password));
                if (result.IsSuccess)
                {
                    navigationService.SetRootPage(new AppShell());
                }
                else
                {
                    Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                        "Login Failed", 
                        result.ErrorMessage ?? "Unknown error"));
                }
            }
            catch(Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                        "Unexpected Error",
                        ex.Message ?? "Unknown error"));
            }
        }
    }
}
