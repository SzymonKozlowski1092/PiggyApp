using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.Logout;
using PiggyApp.Frontend.Application.UserProfile.Profile.Queries;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Settings;

namespace PiggyApp.Frontend.Presentation.ViewModels.MainApp
{
    public partial class HomeViewModel(
        IMediator mediator,
        IShellService shellService,
        IPopupService popupService,
        INavigationService navigationService) : ObservableObject
    {
        [ObservableProperty]
        public partial string Message { get; set; } = "Witaj w PiggyApp";

        [ObservableProperty]
        public partial string AvatarSource { get; set; } = "figma_avatar.png";

        [ObservableProperty]
        public partial bool IsLoading { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasError))]
        public partial string? ErrorMessage { get; set; }

        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        [RelayCommand]
        private Task OpenSettingsAsync() => navigationService.GoToAsync<SettingsViewModel>();

        [RelayCommand]
        private async Task LoadAsync()
        {
            if (IsLoading) return;
            IsLoading = true;
            ErrorMessage = null;
            try
            {
                var result = await mediator.Send(new GetLoggedInUserProfileQuery());
                if (!result.IsSuccess)
                {
                    ErrorMessage = result.Error?.Message ?? "Nie udało się wczytać profilu.";
                    return;
                }
                Message = $"Hej, {result.Value!.Username}";
                AvatarSource = string.IsNullOrWhiteSpace(result.Value.AvatarUrl)
                    ? "figma_avatar.png" : result.Value.AvatarUrl;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ErrorMessage = "Nie udało się wczytać profilu. Spróbuj ponownie.";
            }
            finally { IsLoading = false; }
        }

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
