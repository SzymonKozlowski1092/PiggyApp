using System.Globalization;
using System.Text.RegularExpressions;
using PiggyApp.Shared.Abstractions.Services.Ocr.Models;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;

namespace PiggyApp.Shared.Integrations.Ocr.Services.Google;

/// <summary>Extracts printed values from Polish fiscal receipt text, independently of the OCR provider.</summary>
public static class PolishReceiptTextParser
{
    private const string Money = @"(?:[0-9]{1,3}(?: [0-9]{3})+|[0-9]+)[.,][0-9]{2}";
    private const string Currency = @"(?:PLN|z[łl]\.?|EUR|USD|GBP|CHF|CZK)";
    private const string Suffix = @"\s*[A-G]?(?:\s*" + Currency + @")?\s*";
    private const string Amounts = @"(?<quantity>[0-9]+(?:[.,][0-9]{1,4})?)\s*(?:kg|g|szt\.?|l|opak\.?)?\s*[*x×]\s*(?<price>"
        + Money + @")\s*(?:=\s*)?\s+(?<total>" + Money + ")" + Suffix;
    private const string RecoverableAmounts = @"(?<quantity>[0-9]+(?:[.,][0-9]{1,4})?)\s*(?:kg|g|szt\.?|l|opak\.?)?(?:\s*[*x×]\s*|\s+)(?<price>"
        + Money + @")\s*(?:=\s*)?\s+(?<total>" + Money + @")(?:(?<taxDigit>[08])|\s*[A-G]?)(?:\s*" + Currency + @")?\s*";
    private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking;

    private static readonly Regex FiscalMarker = new(@"\bPARAGON\s+FISKALNY\b", Options);
    private static readonly Regex NonFiscalMarker = new(@"^[#* ]*(?:PARAGON\s+)?NIEFISKALNY[#* ]*$", Options);
    private static readonly Regex Whitespace = new(@"\s+", Options);
    private static readonly Regex DecimalSpacing = new(@"([0-9]) *([.,]) *([0-9])", Options);
    private static readonly Regex ItemWithAmounts = new(@"^(?<name>.+?)\s+" + Amounts + "$", Options);
    private static readonly Regex ItemWithRecoverableAmounts = new(@"^(?<name>.+?)\s+" + RecoverableAmounts + "$", Options);
    private static readonly Regex ItemTotalOnly = new("^" + Money + @"(?:[08]|\s*[A-G]?)(?:\s*" + Currency + @")?\s*$", Options);
    private static readonly Regex ItemWithTotal = new(@"^(?<name>.+?)\s+(?<total>" + Money + ")" + Suffix + "$", Options);
    private static readonly Regex Discount = new(@"^(?<name>(?:RABAT|UPUST|ZNI[ŻZ]KA|BONIFIKATA)\b.*?)\s+(?<amount>-?" + Money + ")" + Suffix + "$", Options);
    private static readonly Regex DiscountStart = new(@"^(?:RABAT|UPUST|ZNI[ŻZ]KA|BONIFIKATA)\b", Options);
    private static readonly Regex TotalLabel = new(@"^(?:SUMA|RAZEM|DO\s+ZAP[ŁL]ATY|[ŁL][ĄA]CZNIE|TOTAL)\s*:?\s*(?:" + Currency + @")?\s*$", Options);
    private static readonly Regex TotalPrefix = new(@"^(?:SUMA|RAZEM|DO\s+ZAP[ŁL]ATY|[ŁL][ĄA]CZNIE|TOTAL)\b\s*:?\s*(?<remainder>.*)$", Options);
    private static readonly Regex SubtotalLabel = new(@"^(?:PTU|VAT|PODATK\p{L}*|RABAT\p{L}*|UPUST\p{L}*)\b", Options);
    private static readonly Regex TotalLine = new(@"^(?:SUMA|RAZEM|DO\s+ZAP[ŁL]ATY|[ŁL][ĄA]CZNIE|TOTAL)\s*:?\s*(?:" + Currency + @"\s*)?(?<total>" + Money + @")\s*(?:" + Currency + @")?\s*$", Options);
    private static readonly Regex AmountOnly = new(@"^(?:" + Currency + @"\s*)?(?<total>" + Money + @")\s*(?:" + Currency + @")?$", Options);
    private static readonly Regex PaymentLabel = new(@"^(?:GOT[ÓO]WKA|KARTA|P[ŁL]ATNO[ŚS][ĆC]|RESZTA|ZAP[ŁL]ACONO|DO\s+ZWROTU)\s*:?\s*(?:" + Currency + @")?\s*$", Options);
    private static readonly Regex Footer = new(@"^(?:SUMA\b|RAZEM\b|DO\s+ZAP[ŁL]ATY\b|[ŁL][ĄA]CZNIE\b|TOTAL\b|PTU\b|VAT\b|PODATEK\b|SPRZEDA[ŻZ]\b|SP[RZ.]*\s*(?:OP|ZW)\b|GOT[ÓO]WKA\b|KARTA\b|P[ŁL]ATNO[ŚS][ĆC]\b|RESZTA\b|ZAP[ŁL]ACONO\b|DO\s+ZWROTU\b|DZI[ĘE]KUJEMY\b)", Options);
    private static readonly Regex Metadata = new(@"^(?:NIP\b|REGON\b|BDO\b|TEL[.: ]|KASJER\b|KASA\b|NR\b|NUMER\b|DATA\b|UL[. ]|WWW\.|[0-9]{4}[-./][0-9]{1,2}[-./][0-9]{1,2}\b|[0-9]{1,2}[-./][0-9]{1,2}[-./][0-9]{4}\b)", Options);
    private static readonly Regex CurrencyToken = new(@"\b(?:PLN|Z[ŁL]|EUR|USD|GBP|CHF|CZK)\b", Options);
    private static readonly Regex DateToken = new(@"\b(?:[0-9]{4}[-./][0-9]{1,2}[-./][0-9]{1,2}|[0-9]{1,2}[-./][0-9]{1,2}[-./][0-9]{4})\b", Options);
    private static readonly Regex PriceToken = new(Money, Options);
    private static readonly Regex DecimalInName = new(@"[0-9]+[.,][0-9]+", Options);
    private static readonly Regex UnreadableAmount = new(@"(?:[0-9?]*[.,][0-9?]*\?[0-9?]*|\?[0-9?]*[.,][0-9?]+|\s\?+(?:\s|$))", Options);
    private static readonly Regex ProductUnit = new(@"^\s*(?:%|(?:ml|cl|l|kg|g|mg|cm|mm|m)\b)", Options);
    private static readonly Regex Multiplication = new(@"[0-9]\s*(?:kg|g|szt\.?|l|opak\.?)?\s*[*x×]", Options);
    // A numeric prefix alone is not enough: brands such as 7Days and 3Bit are new products.
    private static readonly Regex NumericContinuation = new(@"^(?:[+-]?[0-9?]|[*x×])(?:[0-9?+\-.,%*x×= ]|kg|g|szt\.?|l|opak\.?|"
        + Currency + @")*[A-G]?$", Options);
    private static readonly Regex NumericColumn = new(@"(?:^|\s)[+-]?(?:[0-9]+[.,][0-9?]*|[0-9]+(?:kg|g|szt\.?|l|opak\.?)?(?:\s|[*x×]|$)|\?+)", Options);

    public static ApplicationResult<Receipt> Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Unreadable("No receipt text could be recognized.");

        text = text.Replace('\u00a0', ' ').Replace('\u202f', ' ').Replace('\u2212', '-');
        text = DecimalSpacing.Replace(text, "$1$2$3");
        var markers = FiscalMarker.Matches(text);
        if (markers.Count > 1)
            return Unreadable("The image must contain exactly one recognizable receipt.");

        var allLines = SplitLines(text);
        var itemText = markers.Count == 1 ? text[(markers[0].Index + markers[0].Length)..] : text;
        var lines = SplitLines(itemText);
        var nonFiscalMarkers = allLines.Select((line, index) => (line, index))
            .Where(entry => NonFiscalMarker.IsMatch(entry.line)).Select(entry => entry.index).ToArray();
        if (markers.Count == 0 && nonFiscalMarkers.Length > 0)
        {
            if (nonFiscalMarkers.Length > 2)
                return Unreadable("The image must contain exactly one recognizable receipt.");

            var start = nonFiscalMarkers[0] + 1;
            var end = nonFiscalMarkers.Length == 2 ? nonFiscalMarkers[1] : allLines.Length;
            lines = allLines[start..end];
            // A second nonfiscal heading closes the same receipt only after its printed total.
            if (nonFiscalMarkers.Length == 2
                && (!lines.Any(IsReceiptTotalHeading)
                    || ContainsAnotherPurchaseSection(allLines[(end + 1)..])))
                return Unreadable("The image must contain exactly one recognizable receipt.");
        }
        var currencies = CurrencyToken.Matches(text)
            .Select(match => match.Value.ToUpperInvariant())
            .Select(code => code is "ZŁ" or "ZL" ? "PLN" : code)
            .Distinct(StringComparer.Ordinal).ToArray();
        if (currencies.Length > 1)
            return Unreadable("The receipt contains conflicting currency codes.");

        var items = new List<ReceiptItem>();
        var recoveredIndexes = new List<int>();
        var requiresReview = false;
        var hasItemSection = markers.Count == 1 || nonFiscalMarkers.Length > 0;
        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index];
            if (Footer.IsMatch(line))
                break;
            if (IsMetadata(line))
                continue;

            // Join only numeric continuation rows. A following product with its own name
            // must not be swallowed by an unreadable or name-only preceding product.
            var candidate = line;
            var recognized = false;
            var consumed = 1;
            for (var count = 1; count <= 3; count++)
            {
                consumed = count;
                var status = ReadItem(candidate, out var item, out var recovered);
                if (status == ItemStatus.Invalid)
                    break;
                if (status == ItemStatus.Valid)
                {
                    // A wrapped quantity/price row can resemble a product size plus a total.
                    if (item!.Quantity is null && count < 3 && index + count < lines.Length
                        && ItemTotalOnly.IsMatch(lines[index + count])
                        && ItemWithRecoverableAmounts.IsMatch(candidate + " " + lines[index + count]))
                    {
                        candidate += " " + lines[index + count];
                        continue;
                    }
                    if (item.Total < 0 && items.Count == 0)
                    {
                        item = new ReceiptItem(item.Name, null, null, null);
                        requiresReview = true;
                    }
                    if (recovered)
                        recoveredIndexes.Add(items.Count);
                    items.Add(item);
                    recognized = true;
                    break;
                }

                if (count == 3 || index + count >= lines.Length
                    || Footer.IsMatch(lines[index + count]) || IsMetadata(lines[index + count])
                    || !NumericContinuation.IsMatch(lines[index + count]))
                    break;
                candidate += " " + lines[index + count];
            }

            if (!recognized && (hasItemSection || items.Count > 0 || PriceToken.IsMatch(line)
                || Multiplication.IsMatch(line) || DiscountStart.IsMatch(line)))
            {
                requiresReview = true;
                if (ReadPartialName(candidate) is { } name)
                    items.Add(new ReceiptItem(name, null, null, null));
            }
            index += consumed - 1;
        }

        if (items.Count == 0)
            return Unreadable("No receipt items could be recognized.");

        var hasReadableTotal = TryReadReceiptTotal(allLines, out var receiptTotal);
        decimal? sum = null;
        try
        {
            if (items.All(item => item.Total.HasValue))
                sum = items.Sum(item => item.Total!.Value);
        }
        catch (OverflowException)
        {
            requiresReview = true;
        }
        requiresReview |= !hasReadableTotal || !receiptTotal.HasValue || sum != receiptTotal;

        // Keep names when a correction cannot be verified against the whole receipt.
        // Do not approve guessed monetary values merely because other rows were readable.
        if (requiresReview || !receiptTotal.HasValue || !sum.HasValue || sum != receiptTotal)
        {
            foreach (var index in recoveredIndexes)
            {
                items[index] = new ReceiptItem(items[index].Name, null, null, null);
                requiresReview = true;
            }
        }

        requiresReview |= items.Any(item => item.Total is null || item.Quantity is null || item.UnitPrice is null);
        var currency = currencies.SingleOrDefault() ?? (markers.Count == 1 ? "PLN" : null);
        return ApplicationResult<Receipt>.Success(new Receipt(items, currency, ReadDate(text), requiresReview));
    }

    private static ItemStatus ReadItem(string line, out ReceiptItem? item, out bool recovered)
    {
        try
        {
            return TryReadItem(line, out item, out recovered);
        }
        catch (OverflowException)
        {
            item = null;
            recovered = false;
            return ItemStatus.Invalid;
        }
    }

    private static string? ReadPartialName(string line)
    {
        if (NumericContinuation.IsMatch(line) || IsMetadata(line) || Footer.IsMatch(line))
            return null;

        foreach (var pattern in new[] { ItemWithAmounts, ItemWithRecoverableAmounts, Discount, ItemWithTotal })
        {
            var match = pattern.Match(line);
            var name = match.Groups["name"].Value.Trim();
            if (match.Success && ValidName(name))
                return name;
        }
        if (ValidName(line))
            return line;

        // Leading numbers can belong to a product name ("7 Days"). Seek the first
        // numeric column that follows a readable name instead of cutting at that number.
        foreach (Match column in NumericColumn.Matches(line))
        {
            var prefix = line[..column.Index].TrimEnd(' ', '-', '+');
            if (ValidName(prefix))
                return prefix;
        }
        return null;
    }

    private static ItemStatus TryReadItem(string line, out ReceiptItem? item, out bool recovered)
    {
        item = null;
        recovered = false;
        var discount = Discount.Match(line);
        if (discount.Success)
        {
            if (!TryReadDecimal(discount.Groups["amount"].Value, out var amount))
                return ItemStatus.Invalid;
            item = new ReceiptItem(discount.Groups["name"].Value.Trim(), -Math.Abs(amount), null, null);
            return ItemStatus.Valid;
        }

        var match = ItemWithAmounts.Match(line);
        if (!match.Success)
        {
            // OCR may omit '*' or read the final VAT letter B/D as 8/0. Only the line total
            // may lose that single trailing digit; quantity and unit price retain their precision.
            match = ItemWithRecoverableAmounts.Match(line);
            recovered = match.Success;
        }
        if (match.Success)
        {
            var name = match.Groups["name"].Value.Trim();
            if (!ValidName(name) || !TryReadDecimal(match.Groups["quantity"].Value, out var quantity)
                || !TryReadDecimal(match.Groups["price"].Value, out var price)
                || !TryReadDecimal(match.Groups["total"].Value, out var total) || quantity <= 0)
                return ItemStatus.Invalid;
            if (decimal.Round(checked(quantity * price), 2, MidpointRounding.AwayFromZero) != total)
                return ItemStatus.Invalid;
            item = new ReceiptItem(name, total, quantity, price);
            return ItemStatus.Valid;
        }

        // Never fall back to a total-only item when the quantity/price part was unreadable.
        if (Multiplication.IsMatch(line) || DiscountStart.IsMatch(line))
            return ItemStatus.Unrecognized;

        match = ItemWithTotal.Match(line);
        if (!match.Success)
            return ItemStatus.Unrecognized;
        var simpleName = match.Groups["name"].Value.Trim();
        if (!ValidName(simpleName) || !TryReadDecimal(match.Groups["total"].Value, out var simpleTotal))
            return ItemStatus.Invalid;
        item = new ReceiptItem(simpleName, simpleTotal, null, null);
        return ItemStatus.Valid;
    }

    private static bool ValidName(string name) => name.Any(char.IsLetter)
        && !Metadata.IsMatch(name) && !Footer.IsMatch(name)
        && !name.EndsWith('-') && !name.EndsWith('+') && !Multiplication.IsMatch(name) && !UnreadableAmount.IsMatch(name)
        && DecimalInName.Matches(name).All(match => ProductUnit.IsMatch(name[(match.Index + match.Length)..]));

    private static bool IsMetadata(string line) => Metadata.IsMatch(line) || NonFiscalMarker.IsMatch(line)
        || line.All(character => char.IsWhiteSpace(character) || "-=_~*#.".Contains(character));

    private static bool IsReceiptTotalLine(string line) => TotalLine.IsMatch(line) || TotalLabel.IsMatch(line);

    private static bool IsReceiptTotalHeading(string line)
    {
        var prefix = TotalPrefix.Match(line);
        return IsReceiptTotalLine(line) || (prefix.Success && !SubtotalLabel.IsMatch(prefix.Groups["remainder"].Value));
    }

    private static bool LooksLikePurchase(string line) => !IsMetadata(line) && !Footer.IsMatch(line)
        && (ItemWithAmounts.IsMatch(line) || ItemWithRecoverableAmounts.IsMatch(line)
            || ItemWithTotal.IsMatch(line) || ItemTotalOnly.IsMatch(line));

    private static bool ContainsAnotherPurchaseSection(string[] lines)
    {
        for (var index = 0; index < lines.Length; index++)
        {
            if (index > 0 && PaymentLabel.IsMatch(lines[index - 1]) && AmountOnly.IsMatch(lines[index]))
                continue;
            if (IsReceiptTotalHeading(lines[index]) || LooksLikePurchase(lines[index]))
                return true;
        }
        return false;
    }

    private static bool TryReadReceiptTotal(string[] lines, out decimal? total)
    {
        total = null;
        for (var index = 0; index < lines.Length; index++)
        {
            var match = TotalLine.Match(lines[index]);
            if (!match.Success && TotalLabel.IsMatch(lines[index]))
            {
                if (index + 1 >= lines.Length)
                    return false;
                match = AmountOnly.Match(lines[++index]);
                if (!match.Success)
                    return false;
            }
            if (!match.Success)
            {
                var prefix = TotalPrefix.Match(lines[index]);
                if (prefix.Success && !SubtotalLabel.IsMatch(prefix.Groups["remainder"].Value))
                    return false;
                continue;
            }
            if (!TryReadDecimal(match.Groups["total"].Value, out var amount)
                || (total.HasValue && total.Value != amount))
                return false;
            total = amount;
        }
        return true;
    }

    private static DateOnly? ReadDate(string text)
    {
        DateOnly? result = null;
        string[] formats = ["yyyy-M-d", "d-M-yyyy"];
        foreach (Match match in DateToken.Matches(text))
        {
            var value = match.Value.Replace('.', '-').Replace('/', '-');
            if (!DateOnly.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                continue;
            if (result.HasValue && result.Value != date)
                return null;
            result = date;
        }
        return result;
    }

    private static string[] SplitLines(string text) => text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
        .Select(line => Whitespace.Replace(line, " ").Trim()).Where(line => line.Length > 0).ToArray();

    private static bool TryReadDecimal(string value, out decimal number) => decimal.TryParse(
        value.Replace(" ", string.Empty).Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
        CultureInfo.InvariantCulture, out number);

    private static ApplicationResult<Receipt> Unreadable(string message) =>
        ApplicationResult<Receipt>.Failure(new UnprocessableEntity(message));

    private enum ItemStatus { Unrecognized, Valid, Invalid }
}
