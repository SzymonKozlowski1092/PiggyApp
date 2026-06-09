using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Auth.Commands.ConfirmEmail;
using PiggyApp.Frontend.Application.Auth.Commands.SendEmailVerificationCode;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Auth.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Auth
{
    public partial class VerifyEmailViewModel(
        IMediator mediator,
        IPopupService popupService,
        INavigationService navigationService) : ObservableObject, IParameterReceiver<EmailToVerifyParameter>
    {
        [ObservableProperty]
        public partial string Email { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Code { get; set; } = string.Empty;

        public async Task Initialize(EmailToVerifyParameter parameter)
        {
            Email = parameter.Email;
        }

        [RelayCommand]
        private async Task VerifyEmailAsync()
        {
            var result = await mediator.Send(new ConfirmEmailCommand(Email, Code));
            if(!result.IsSuccess)
            {
                await popupService.ShowInfoAsync(
                "Nie udało się potwierdzić adresu email",
                result.Error!.Message ?? "Nie możemy ci wyjaśnić dlaczego, ale coś poszło nie tak :(. Spróbuj za chwilę");
                
                Code = string.Empty;

                return;
            }

            await navigationService.GoToAndClearStackAsync<LoginViewModel>();
            await popupService.ShowInfoAsync(
                "Twoje konto zostało aktywowane",
                "Wszystko poszło tak jak miało pójść ;). Możesz teraz zalogować się do swojego konta.");

            Code = string.Empty;
        }

        [RelayCommand]
        private async Task ResendCodeAsync()
        {
            var result = await mediator.Send(new SendEmailVerificationCodeCommand(Email));
            if (!result.IsSuccess)
            {
                await popupService.ShowInfoAsync(
                "Coś poszło nie tak, przpraszamy",
                result.Error!.Message ?? "Jeszcze nie wiemy co jest nie tak, ale napewno kiedyś się dowiemy, obiecujemy (chyba)");
            }

            await popupService.ShowInfoAsync(
                "Kod został wysłany ponownie",
                "Sprawdź swoją skrzynkę pocztową, kod powinien tam być o ile nie zrobiłeś tego za szybko :/.");
        }

        [RelayCommand]
        private async Task CancelEmailVerificationAsync()
        {
            await navigationService.GoToAndClearStackAsync<LoginViewModel>();
        }
    }
}
