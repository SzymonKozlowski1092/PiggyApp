using PiggyApp.Expenses.Application.Expenses.Queries.GetBalances;
using Xunit;

namespace PiggyApp.Expenses.Application.Tests.Expenses.Queries.GetBalances;

public sealed class GetBalancesQueryValidatorTests
{
    private readonly GetBalancesQueryValidator _validator = new();

    [Fact]
    public void Validate_NonEmptyThreadId_AcceptsQuery() =>
        Assert.True(_validator.Validate(new GetBalancesQuery(Guid.NewGuid())).IsValid);

    [Fact]
    public void Validate_EmptyThreadId_RejectsThreadId()
    {
        var result = _validator.Validate(new GetBalancesQuery(Guid.Empty));

        Assert.False(result.IsValid);
        Assert.Equal(nameof(GetBalancesQuery.ThreadId), Assert.Single(result.Errors).PropertyName);
    }
}
