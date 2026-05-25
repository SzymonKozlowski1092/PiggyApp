using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.UserProfile.Domain.Errors;

namespace PiggyApp.UserProfile.Domain.ValueObjects
{
    public sealed record FullName
    {
        public string FirstName { get; private init; } = null!;
        public string LastName { get; private init; } = null!;

        private FullName(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public static DomainResult<FullName> Create(string firstName, string lastName)
        {
            if(string.IsNullOrWhiteSpace(firstName))
            {
                return DomainResult<FullName>.Failure(DomainErrors.FullName.FirstNameEmpty());
            }
            if (string.IsNullOrWhiteSpace(lastName))
            {
                return DomainResult<FullName>.Failure(DomainErrors.FullName.LastNameEmpty());
            }

            firstName = firstName.Trim();
            lastName = lastName.Trim();

            if(firstName.Length > 100)
            {
                return DomainResult<FullName>.Failure(DomainErrors.FullName.FirstNameTooLong());
            }
            if(lastName.Length > 100)
            {
                return DomainResult<FullName>.Failure(DomainErrors.FullName.LastNameTooLong());
            }
            if (firstName.Any(@char => !char.IsLetter(@char))) { 
                return DomainResult<FullName>.Failure(DomainErrors.FullName.FirstNameInvalidCharacters());
            }
            if(lastName.Any(@char => !char.IsLetter(@char)))
            {
                return DomainResult<FullName>.Failure(DomainErrors.FullName.LastNameInvalidCharacters());
            }

            return DomainResult<FullName>.Success(new FullName(firstName, lastName));
        }
    }
}
