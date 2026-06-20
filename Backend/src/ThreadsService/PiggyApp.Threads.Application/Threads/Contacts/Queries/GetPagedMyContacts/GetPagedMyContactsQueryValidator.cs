using FluentValidation;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.Threads.Contacts.Queries.GetPagedMyContacts
{
    public sealed class GetPagedMyContactsQueryValidator : AbstractValidator<GetPagedMyContactsQuery>
    {
        public GetPagedMyContactsQueryValidator()
        {
            RuleFor(query => query.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("PageSize must be between 1 and 100");

            RuleFor(query => query.PageNumber)
                .GreaterThanOrEqualTo(1)
                .WithMessage("PageNumber must be greater than or equal to 1");

            RuleFor(query => query.SortBy)
                .Must(value =>
                    value is null ||
                    value == nameof(ContactThread.UpdatedAt) ||
                    value == GetPagedMyContactsSortFields.Name)
                .WithMessage("Unsupported SortBy value");

            RuleFor(query => query.SortDirection)
                .IsInEnum();
        }
    }
}
