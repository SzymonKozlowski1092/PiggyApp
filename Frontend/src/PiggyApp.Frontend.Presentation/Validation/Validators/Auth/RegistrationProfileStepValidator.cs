//using PiggyApp.Frontend.Presentation.Models.Auth.Registration;

//namespace PiggyApp.Frontend.Presentation.Validation.Validators;

//public class RegistrationProfileStepValidator : IValidator<RegistrationProfileStep>
//{
//    public ValidationResult Validate(RegistrationProfileStep model)
//    {
//        var result = new ValidationResult();

//        if (string.IsNullOrWhiteSpace(model.Username))
//        {
//            result.Errors.Add("Nazwa użytkownika jest wymagana");
//        }
//        else
//        {
//            var username = model.Username.Trim();

//            if (username.Length < 1)
//                result.Errors.Add("Nazwa użytkownika musi mieć minimum 1 znak");

//            if (username.Length > 40)
//                result.Errors.Add("Nazwa użytkownika może mieć maksymalnie 40 znaków");
//        }

//        if (model.CurrencyId <= 0)
//        {
//            result.Errors.Add("Wybierz walutę");
//        }

//        if (model.LanguageId <= 0)
//        {
//            result.Errors.Add("Wybierz język");
//        }

//        if (!string.IsNullOrWhiteSpace(model.AvatarUrl))
//        {
//            bool validUri = Uri.TryCreate(
//                model.AvatarUrl,
//                UriKind.Absolute,
//                out _);

//            if (!validUri)
//                result.Errors.Add("Niepoprawny adres avatara");
//        }

//        return result;
//    }
//}