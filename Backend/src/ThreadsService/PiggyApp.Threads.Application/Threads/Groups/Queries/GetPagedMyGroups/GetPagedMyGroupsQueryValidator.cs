using FluentValidation;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.Threads.Groups.Queries.GetPagedMyGroups
{
    public sealed class GetPagedMyGroupsQueryValidator : AbstractValidator<GetPagedMyGroupsQuery>
    {
        public GetPagedMyGroupsQueryValidator()
        {
            RuleFor(q => q.PageSize)
                .NotEmpty().WithMessage("PageSize is required")
                .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100");

            RuleFor(q => q.PageNumber)
                .NotEmpty().WithMessage("PageNumber is required")
                .GreaterThanOrEqualTo(1).WithMessage("PageNumber must be greater than or equal to 1");

            RuleFor(q => q.SortBy)
                   .Must(value =>
                        value is null ||
                        value == nameof(GroupThread.UpdatedAt) ||
                        value == nameof(GroupThread.Name))
                   .WithMessage("Unsupported SortBy value.\nValid values are 'UpdatedAt' and 'Name'.");

            RuleFor(q => q.SortDirection)
                .IsInEnum();
        }
    }
}
