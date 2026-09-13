using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItemAllocations;

namespace PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations
{
    public sealed record AllocationContext
    {
        public decimal TotalOriginalCurrency { get; }
        public decimal TotalThreadCurrency { get; }
        public AllocationPrecision Precision { get; }

        private AllocationContext(
            decimal totalOriginalCurrency,
            decimal totalThreadCurrency,
            AllocationPrecision precision)
        {
            TotalOriginalCurrency = totalOriginalCurrency;
            TotalThreadCurrency = totalThreadCurrency;
            Precision = precision;
        }

        public static DomainResult<AllocationContext> Create(
            decimal totalOriginalCurrency,
            decimal totalThreadCurrency,
            AllocationPrecision precision)
        {
            if (precision is null)
                return DomainResult<AllocationContext>.Failure(DomainErrors.Allocation.PrecisionRequired());

            var roundedOriginal = decimal.Round(
                totalOriginalCurrency, precision.OriginalCurrencyScale, AllocationPrecision.RoundingMode);
            var roundedThread = decimal.Round(
                totalThreadCurrency, precision.ThreadCurrencyScale, AllocationPrecision.RoundingMode);

            if (roundedOriginal <= 0m || roundedThread <= 0m)
                return DomainResult<AllocationContext>.Failure(DomainErrors.Allocation.InvalidTotals());

            return DomainResult<AllocationContext>.Success(
                new AllocationContext(roundedOriginal, roundedThread, precision));
        }
    }
}
