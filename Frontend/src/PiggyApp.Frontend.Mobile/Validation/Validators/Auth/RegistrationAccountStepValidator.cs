using PiggyApp.Frontend.Mobile.Models.Auth.Registration;
using System.Net.Mail;

namespace PiggyApp.Frontend.Mobile.Validation.Validators.Auth
{
    public sealed class RegistrationAccountStepValidator : IValidator<RegistrationAccountStep>
    {
        public ValidationResult Validate(RegistrationAccountStep model)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(model.Email))
            {
                result.Errors.Add("E-mail jest wymagany");
            }
            else
            {
                try
                {
                    var addr = new MailAddress(model.Email.Trim());
                    if (addr.Address != model.Email.Trim())
                        result.Errors.Add("Niepoprawny adres e-mail");
                }
                catch
                {
                    result.Errors.Add("Niepoprawny adres e-mail");
                }
            }

            if (string.IsNullOrWhiteSpace(model.Password))
            {
                result.Errors.Add("Hasło jest wymagane");
            }
            else
            {
                if (model.Password.Length < 8)
                    result.Errors.Add("Hasło musi mieć co najmniej 8 znaków");

                if (!model.Password.Any(char.IsDigit))
                    result.Errors.Add("Hasło musi zawierać przynajmniej jedną cyfrę");

                if (!model.Password.Any(char.IsUpper))
                    result.Errors.Add("Hasło musi zawierać przynajmniej jedną dużą literę");
            }

            if (string.IsNullOrWhiteSpace(model.ConfirmPassword))
            {
                result.Errors.Add("Powtórzenie hasła jest wymagane");
            }
            else if (model.Password != model.ConfirmPassword)
            {
                result.Errors.Add("Hasła nie są takie same");
            }

            return result;
        }
    }
}
