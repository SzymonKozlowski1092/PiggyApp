using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.SendEmailVerificationCode;
using PiggyApp.Frontend.Mobile.Popups.Common.Dialog;
using PiggyApp.Frontend.Mobile.Views.Auth;

namespace PiggyApp.Frontend.Mobile.ViewModels.Auth
{
    public partial class EmailVerificationInputViewModel(IMediator mediator) : ObservableObject
    {
        public Popup? Popup { get; set; }

        [ObservableProperty]
        public partial string Email {  get; set; } = string.Empty;

        [RelayCommand]
        private async Task NextAsync()
        {
            if (!IsEmailValid(Email))
            {
                return;
            }

            if (Popup is not null)
                await Popup.CloseAsync();

            var sendEmailResult = await mediator.Send(new SendEmailVerificationCodeCommand(Email));
            if (!sendEmailResult.IsSuccess)
            {

                Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                        "Nie można wysłać email :(",
                        sendEmailResult.ErrorMessage ?? "Nie znamy przczyny tego błędu, ale ktoś się tym zajmie (chyba)"));
                return;
            }

            await Shell.Current.GoToAsync(nameof(VerifyEmailPage), new Dictionary<string, object>
            {
                ["Email"] = Email
            });
        }

        [RelayCommand]
        private async Task CancelAsync()
        {
            if (Popup is not null)
                await Popup.CloseAsync();

        }

        private bool IsEmailValid(string email)
        {
            return !string.IsNullOrWhiteSpace(email)
                   && System.Text.RegularExpressions.Regex.IsMatch(
                       email,
                       @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
