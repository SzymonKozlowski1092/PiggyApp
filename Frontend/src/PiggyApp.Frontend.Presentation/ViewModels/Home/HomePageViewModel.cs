using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.Logout;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;

namespace PiggyApp.Frontend.Presentation.ViewModels.MainApp
{
    public partial class HomeViewModel(
        IMediator mediator,
        IShellService shellService,
        IPopupService popupService) : ObservableObject
    {
        [ObservableProperty]
        public partial string Message { get; set; } = string.Empty;

        [RelayCommand]
        private async Task LogoutAsync()
        {
            try
            {
                var result = await mediator.Send(new LogoutCommand());
                if (result.IsSuccess)
                {
                    await shellService.SwitchToAuthShellAsync();
                }
                else
                {
                    await popupService.ShowErrorAsync(
                        "Nie udało się wylogować",
                        result.Error?.Message ?? "Spróbuj ponownie za chwilę.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                await popupService.ShowErrorAsync(
                    "Nie udało się wylogować",
                    "Wystąpił nieoczekiwany błąd. Spróbuj ponownie za chwilę.");
            }
        }
    }
}
