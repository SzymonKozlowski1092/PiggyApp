using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.ConfirmEmail;
using PiggyApp.Frontend.Application.Auth.Commands.SendEmailVerificationCode;
using PiggyApp.Frontend.Mobile.Popups.Common.Dialog;
using PiggyApp.Frontend.Mobile.Views;

namespace PiggyApp.Frontend.Mobile.ViewModels.Auth
{
    [QueryProperty(nameof(Email), "Email")]
    public partial class VerifyEmailViewModel(
        IMediator mediator) : ObservableObject
    {
        [ObservableProperty]
        public partial string Email { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Code { get; set; } = string.Empty;


        [RelayCommand]
        private async Task VerifyEmailAsync()
        {
            var result = await mediator.Send(new ConfirmEmailCommand(Email, Code));
            if(!result.IsSuccess)
            {
                Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                "Nie udało się potwierdzić adresu email",
                result.ErrorMessage ?? "Nie możemy ci wyjaśnić dlaczego, ale coś poszło nie tak :(. Spróbuj za chwilę"));
                
                Code = string.Empty;

                return;
            }

            await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
            Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                "Twoje konto zostało aktywowane",
                "Wszystko poszło tak jak miało pójść ;). Możesz teraz zalogować się do swojego konta."));

            Code = string.Empty;
        }

        [RelayCommand]
        private async Task ResendCodeAsync()
        {
            var result = await mediator.Send(new SendEmailVerificationCodeCommand(Email));
            if (!result.IsSuccess)
            {
                Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                "Coś poszło nie tak, przpraszamy",
                result.ErrorMessage ?? "Jeszcze nie wiemy co jest nie tak, ale napewno kiedyś się dowiemy, obiecujemy (chyba)"));
            }

            Shell.Current.CurrentPage.ShowPopup(new PopupDialogInfoPage(
                "Kod został wysłany ponownie",
                "Sprawdź swoją skrzynkę pocztową, kod powinien tam być o ile nie zrobiłeś tego za szybko :/."));
        }

        [RelayCommand]
        private async Task CancelEmailVerificationAsync()
        {
            await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
        }
    }
}
