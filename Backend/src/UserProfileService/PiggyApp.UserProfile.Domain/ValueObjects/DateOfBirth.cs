using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.UserProfile.Domain.Errors;

namespace PiggyApp.UserProfile.Domain.ValueObjects
{
    public sealed record DateOfBirth
    {
        public DateOnly Value { get; private init; }

        private DateOfBirth()
        {
        }

        private DateOfBirth(DateOnly value)
        {
            Value = value;
        }

        public static DomainResult<DateOfBirth> Create(DateOnly value, DateOnly? today = null)
        {
            var todayDate = today ?? DateOnly.FromDateTime(DateTime.UtcNow);

            if (value > todayDate)
            {
                return DomainResult<DateOfBirth>.Failure(
                    DomainErrors.DateOfBirthCannotBeInTheFuture());
            }

            return DomainResult<DateOfBirth>.Success(new DateOfBirth(value));
        }

        public int GetAge(DateOnly? today = null)
        {
            var todayDate = today ?? DateOnly.FromDateTime(DateTime.UtcNow);

            var age = todayDate.Year - Value.Year;
            if (todayDate < Value.AddYears(age))
            {
                age--;
            }
            return age;
        }
    }
}
