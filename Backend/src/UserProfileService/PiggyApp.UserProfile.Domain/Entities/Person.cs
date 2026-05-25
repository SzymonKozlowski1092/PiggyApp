using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.UserProfile.Domain.Errors;
using PiggyApp.UserProfile.Domain.ValueObjects;

namespace PiggyApp.UserProfile.Domain.Entities
{
    public sealed class Person
    {
        public Guid UserId { get; private set; } //PK - Shared with User

        public FullName FullName { get; private set; } = null!;
        public DateOfBirth DateOfBirth { get; private set; } = null!;

        private Person() { }

        private Person(Guid userId, FullName fullName, DateOfBirth dateOfBirth)
        {
            UserId = userId;
            FullName = fullName;
            DateOfBirth = dateOfBirth;
        }

        public static DomainResult<Person> Create(
            Guid userId, string firstName, string lastName, DateOnly dateOfBirth, DateOnly? today = null)
        {
            if (userId == Guid.Empty)
            {
                return DomainResult<Person>.Failure(DomainErrors.Person.UserIdRequired());
            }

            var fullName = FullName.Create(firstName, lastName);
            if (fullName.IsFailure)
            {
                return DomainResult<Person>.Failure(DomainErrors.Person.FullNameValidationError(fullName.Error!));
            }

            var todayDate = today ?? DateOnly.FromDateTime(DateTime.UtcNow);
            
            var dateOfBirthResult = DateOfBirth.Create(dateOfBirth, todayDate);
            if (dateOfBirthResult.IsFailure)
            {
                return DomainResult<Person>.Failure(DomainErrors.Person.DateOfBirthValidationError(dateOfBirthResult.Error!));
            }

            return DomainResult<Person>.Success(new Person(userId, fullName.Value!, dateOfBirthResult.Value!));
        }
        
        public DomainResult<Person> ChangeFullName(string firstName, string lastName)
        {
            var fullNameResult = FullName.Create(firstName, lastName);

            if (fullNameResult.IsFailure)
            {
                return DomainResult<Person>.Failure(
                    DomainErrors.Person.FullNameValidationError(fullNameResult.Error!));
            }

            FullName = fullNameResult.Value!;

            return DomainResult<Person>.Success(this);
        }

        public DomainResult<Person> ChangeDateOfBirth(
            DateOnly dateOfBirth,
            DateOnly? today = null)
        {
            var todayDate = today ?? DateOnly.FromDateTime(DateTime.UtcNow);

            var dateOfBirthResult = DateOfBirth.Create(dateOfBirth, todayDate);
            if (dateOfBirthResult.IsFailure)
            {
                return DomainResult<Person>.Failure(
                    DomainErrors.Person.DateOfBirthValidationError(dateOfBirthResult.Error!));
            }

            DateOfBirth = dateOfBirthResult.Value!;

            return DomainResult<Person>.Success(this);
        }

        public int GetAge(DateOnly? today = null)
        {
            var todayDate = today ?? DateOnly.FromDateTime(DateTime.UtcNow);
            return DateOfBirth.GetAge(todayDate);
        }
    }
}
