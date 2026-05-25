using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Backend.Shared.Application.Domain.Results
{
    public class DomainResult<T> : DomainResult
    {
        public T? Value { get; }

        protected DomainResult(bool isSuccess, T? value = default, DomainError? error = null)
            : base(isSuccess, error)
        {
            Value = value;
        }

        public static DomainResult<T> Success(T value) => new DomainResult<T>(true, value);

        public static new DomainResult<T> Failure(DomainError error) => new DomainResult<T>(false, default, error);
    }
}
