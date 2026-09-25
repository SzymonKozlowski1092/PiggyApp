using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.ValueObjects.SplitMethod;

namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class SplitMethod
    {
        public int Id { get; private set; }
        public SplitMethodName Name { get; private set; } = default!;
        public bool IsActive { get; private set; } = false;

        public SplitMethod() { }

        public SplitMethod(int id, SplitMethodName name, bool isActive)
        {
            Id = id;
            Name = name;
            IsActive = isActive;
        }

        public static SplitMethod CreateSeed(int id, string name, bool isActive = false)
        {
            if(id <= 0)
                throw new ArgumentException(DomainErrors.SplitMethod.InvalidId().Message);

            var createNameResult = SplitMethodName.Create(name);
            if (createNameResult.IsFailure)
                throw new ArgumentException(createNameResult.Error?.Message);

            return new SplitMethod(id, createNameResult.Value!, isActive);
        }

        public static DomainResult<SplitMethod> Create(int id, string name, bool isActive = false)
        {
            if (id <= 0)
                return DomainResult<SplitMethod>.Failure(DomainErrors.SplitMethod.InvalidId());

            var createNameResult = SplitMethodName.Create(name);
            if (createNameResult.IsFailure)
                return DomainResult<SplitMethod>.Failure(createNameResult.Error!);

            return DomainResult<SplitMethod>.Success(new SplitMethod(id, createNameResult.Value!, isActive));
        }
    }
}
