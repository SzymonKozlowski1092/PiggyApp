using System.Globalization;
using System.Text.RegularExpressions;
using Azure.AI.DocumentIntelligence;
using PiggyApp.Shared.Abstractions.Services.Ocr.Models;

namespace PiggyApp.Shared.Integrations.Ocr.Services.Azure;

internal static class PolishReceiptLineReconciler
{
    private static readonly Regex ItemPattern = new(
        @"^\s*(?<name>.+?)\s*(?<quantity>[0-9]+(?:[.,][0-9]{1,4})?)\s*(?:kg|szt\.?|l)?\s*[*x×]\s*(?<price>[0-9]+[.,][0-9]{2}0?)\s+(?<total>[0-9]+[.,][0-9]{2}0?)\s*[A-G]?\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline | RegexOptions.NonBacktracking);

    private static readonly Regex TotalPattern = new(
        @"^\s*(?:PLN\s*)?(?<total>[0-9]+(?:[.,][0-9]{2})?)\s*(?:PLN)?\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

    private static readonly Regex Whitespace = new(@"\s+", RegexOptions.NonBacktracking);

    public static List<ReceiptItem> Reconcile(
        List<ReceiptItem> items,
        IReadOnlyList<DocumentField> itemFields,
        DocumentField? receiptTotal,
        string? currencyCode,
        string? documentContent)
    {
        if (currencyCode != "PLN" || !TryReadTotal(receiptTotal, documentContent, out var expectedTotal))
            return items;

        var candidates = new List<ReceiptItem>(items.Count);
        var changed = false;
        decimal sum = 0;
        for (var index = 0; index < items.Count; index++)
        {
            var original = items[index];
            var candidate = !HasConsistentAmounts(original)
                && TryReadItem(itemFields[index], documentContent, original.Name, out var parsed)
                ? parsed!
                : original;

            changed |= candidate != original;
            candidates.Add(candidate);
            if (candidate.Total is not { } total)
                return items;
            try
            {
                sum = checked(sum + total);
            }
            catch (OverflowException)
            {
                return items;
            }
        }

        return changed && sum == expectedTotal ? candidates : items;
    }

    private static bool HasConsistentAmounts(ReceiptItem item)
    {
        if (item.Quantity is not { } quantity || item.UnitPrice is not { } price || quantity <= 0 || price <= 0)
            return false;

        try
        {
            return decimal.Round(checked(quantity * price), 2, MidpointRounding.AwayFromZero) == item.Total;
        }
        catch (OverflowException)
        {
            return false;
        }
    }

    private static bool TryReadItem(DocumentField field, string? documentContent, string name, out ReceiptItem? item)
    {
        item = null;
        var content = GetContent(field, documentContent);
        if (content is null)
            return false;

        var match = ItemPattern.Match(content);
        if (!match.Success
            || !string.Equals(NormalizeName(match.Groups["name"].Value), NormalizeName(name), StringComparison.OrdinalIgnoreCase)
            || !TryReadDecimal(match.Groups["quantity"].Value, out var quantity)
            || !TryReadDecimal(match.Groups["price"].Value, out var price)
            || !TryReadDecimal(match.Groups["total"].Value, out var total)
            || quantity <= 0 || price <= 0)
            return false;

        try
        {
            if (decimal.Round(checked(quantity * price), 2, MidpointRounding.AwayFromZero) != total)
                return false;
        }
        catch (OverflowException)
        {
            return false;
        }

        item = new ReceiptItem(name, total, quantity, price);
        return true;
    }

    internal static bool TryReadTotal(DocumentField? field, string? documentContent, out decimal total)
    {
        total = default;
        if (field?.FieldType != DocumentFieldType.Currency || field.ValueCurrency is not { } currency)
            return false;

        var content = GetContent(field, documentContent);
        if (content is not null)
        {
            var match = TotalPattern.Match(content);
            return match.Success && TryReadDecimal(match.Groups["total"].Value, out total);
        }

        if (!double.IsFinite(currency.Amount))
            return false;

        try
        {
            total = checked((decimal)currency.Amount);
            return total >= 0 && total == decimal.Round(total, 2);
        }
        catch (OverflowException)
        {
            return false;
        }
    }

    private static string? GetContent(DocumentField field, string? documentContent)
    {
        if (!string.IsNullOrWhiteSpace(field.Content))
            return field.Content;

        if (string.IsNullOrEmpty(documentContent) || field.Spans.Count == 0)
            return null;

        var parts = new List<string>(field.Spans.Count);
        var previousEnd = -1;
        foreach (var span in field.Spans.OrderBy(span => span.Offset))
        {
            if (span.Offset < 0 || span.Length <= 0 || span.Offset < previousEnd
                || span.Offset > documentContent.Length - span.Length)
                return null;

            parts.Add(documentContent.Substring(span.Offset, span.Length));
            previousEnd = span.Offset + span.Length;
        }

        return string.Join(' ', parts);
    }

    private static string NormalizeName(string name) => Whitespace.Replace(name.Trim(), " ");

    private static bool TryReadDecimal(string value, out decimal number) => decimal.TryParse(
        value.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out number);
}
