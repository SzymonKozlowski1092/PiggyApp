//using PiggyApp.Frontend.Presentation.Models.Auth.Registration;

//namespace PiggyApp.Frontend.Presentation.Validation.Validators;

//public class CreatePersonValidator : IValidator<Crea>
//{
//    public ValidationResult Validate(RegistrationPersonStep model)
//    {
//        var result = new ValidationResult();

//        if (string.IsNullOrWhiteSpace(model.FirstName))
//        {
//            result.Errors.Add("Imię jest wymagane");
//        }
//        else if (model.FirstName.Trim().Length < 2)
//        {
//            result.Errors.Add("Imię musi mieć minimum 2 znaki");
//        }

//        if (string.IsNullOrWhiteSpace(model.LastName))
//        {
//            result.Errors.Add("Nazwisko jest wymagane");
//        }
//        else if (model.LastName.Trim().Length < 2)
//        {
//            result.Errors.Add("Nazwisko musi mieć minimum 2 znaki");
//        }

//        if (model.DateOfBirth == default)
//        {
//            result.Errors.Add("Data urodzenia jest wymagana");
//            return result;
//        }

//        if (model.DateOfBirth > DateTime.Today)
//        {
//            result.Errors.Add("Data urodzenia nie może być z przyszłości");
//        }

//        return result;
//    }
//}