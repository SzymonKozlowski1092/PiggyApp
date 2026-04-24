using PiggyApp.Frontend.Mobile.Abstractions.Common.Validators;
using System.Net.Mail;

namespace PiggyApp.Frontend.Mobile.Common.Validators
{
    public class EmailValidator : IInputValidator
    {
        public string Message { get; set; } = "Niepoprawny adres e-mail";
        public bool AllowEmpty { get; set; }

        public bool Validate(string? text, out string errorMessage)
        {
            var value = text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                var isValidEmpty = AllowEmpty;
                errorMessage = isValidEmpty ? string.Empty : "E-mail jest wymagany";
                return isValidEmpty;
            }

            try
            {
                var addr = new MailAddress(value);
                var isValid = addr.Address == value;
                errorMessage = isValid ? string.Empty : Message;
                return isValid;
            }
            catch
            {
                errorMessage = Message;
                return false;
            }
        }
    }
}
