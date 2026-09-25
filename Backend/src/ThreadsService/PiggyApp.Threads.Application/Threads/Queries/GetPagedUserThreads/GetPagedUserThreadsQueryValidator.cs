using FluentValidation;

namespace PiggyApp.Threads.Application.Threads.Queries.GetPagedUserThreads
{
    public sealed class GetPagedUserThreadsQueryValidator : AbstractValidator<GetPagedUserThreadsQuery>
    {
        public GetPagedUserThreadsQueryValidator()
        {
            RuleFor(query => query.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("PageSize must be between 1 and 100");

            RuleFor(query => query.PageNumber)
                .GreaterThanOrEqualTo(1)
                .WithMessage("PageNumber must be greater than or equal to 1");

            RuleFor(query => query.ThreadType)
                .IsInEnum();
        }
    }
}
