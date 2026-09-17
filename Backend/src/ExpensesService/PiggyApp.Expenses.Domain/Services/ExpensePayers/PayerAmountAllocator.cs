using System.Numerics;
using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.Payers;

namespace PiggyApp.Expenses.Domain.Services.ExpensePayers
{
    internal static class PayerAmountAllocator
    {
        internal static DomainResult<decimal[]> Allocate(
            IReadOnlyList<CreatePayer> payers,
            decimal totalOriginalCurrency,
            decimal totalThreadCurrency,
            int threadCurrencyPrecision)
        {
            var weights = payers.Select(p => ToScaledInteger(p.AmountPaidOriginalCurrency, 28)).ToArray();
            var totalWeight = weights.Aggregate(BigInteger.Zero, (sum, weight) => sum + weight);
            if (totalWeight != ToScaledInteger(totalOriginalCurrency, 28))
                return DomainResult<decimal[]>.Failure(DomainErrors.Expense.PayersTotalNotEqualToExpenseTotal());

            if (payers.Count == 0)
                return totalThreadCurrency == 0m
                    ? DomainResult<decimal[]>.Success([])
                    : DomainResult<decimal[]>.Failure(DomainErrors.Expense.PayersTotalNotEqualToExpenseTotal());

            var totalUnits = ToScaledInteger(totalThreadCurrency, threadCurrencyPrecision);
            if (totalUnits < BigInteger.Zero || totalUnits > (BigInteger)decimal.MaxValue)
                return DomainResult<decimal[]>.Failure(DomainErrors.Expense.AmountsOutOfRange());

            var units = new BigInteger[payers.Count];
            var remainders = new BigInteger[payers.Count];
            var assignedUnits = BigInteger.Zero;
            for (var index = 0; index < payers.Count; index++)
            {
                units[index] = BigInteger.DivRem(totalUnits * weights[index], totalWeight, out remainders[index]);
                assignedUnits += units[index];
            }

            var remainingUnits = (int)(totalUnits - assignedUnits);
            if (remainingUnits > 0)
            {
                var order = Enumerable.Range(0, payers.Count)
                    .OrderByDescending(index => remainders[index])
                    .ThenBy(index => payers[index].ThreadMemberId);

                foreach (var index in order.Take(remainingUnits))
                    units[index]++;
            }

            var factor = (decimal)BigInteger.Pow(10, threadCurrencyPrecision);
            return DomainResult<decimal[]>.Success(units.Select(value => (decimal)value / factor).ToArray());
        }

        private static BigInteger ToScaledInteger(decimal value, int targetScale)
        {
            var bits = decimal.GetBits(value);
            var coefficient = (BigInteger)(uint)bits[0]
                + ((BigInteger)(uint)bits[1] << 32)
                + ((BigInteger)(uint)bits[2] << 64);
            var scale = (bits[3] >> 16) & 0xff;
            if (bits[3] < 0)
                coefficient = -coefficient;

            return targetScale >= scale
                ? coefficient * BigInteger.Pow(10, targetScale - scale)
                : coefficient / BigInteger.Pow(10, scale - targetScale);
        }
    }
}
