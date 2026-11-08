using Azure;
using Azure.AI.DocumentIntelligence;
using PiggyApp.Shared.Abstractions.Services.Ocr.Models;
using PiggyApp.Shared.Abstractions.Services.Ocr.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using System.Text.Json;

namespace PiggyApp.Shared.Integrations.Ocr.Services.Azure
{
    public sealed class AzureReceiptParser(DocumentIntelligenceClient client) : IReceiptParser
    {
        public async Task<ApplicationResult<Receipt>> ParseReceiptAsync(byte[] receiptPhoto, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            if (receiptPhoto is null || receiptPhoto.Length == 0)
                return ApplicationResult<Receipt>.Failure(new BadRequest("Receipt photo is required."));

            try
            {
                var operation = await client.AnalyzeDocumentAsync(
                    WaitUntil.Completed, "prebuilt-receipt", BinaryData.FromBytes(receiptPhoto), ct)
                    .ConfigureAwait(false);

                ct.ThrowIfCancellationRequested();
                return MapReceipt(operation.Value);
            }
            catch (RequestFailedException ex)
            {
                ct.ThrowIfCancellationRequested();

                if (ex.Status is 400 or 413 or 415 or 422)
                    return UnreadableReceipt("Azure Document Intelligence could not process the receipt image.");

                return ApplicationResult<Receipt>.Failure(
                    new BadGateway("Azure Document Intelligence could not complete the receipt analysis."));
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                return ApplicationResult<Receipt>.Failure(
                    new BadGateway("Azure Document Intelligence receipt analysis timed out."));
            }
            catch (HttpRequestException)
            {
                ct.ThrowIfCancellationRequested();
                return ApplicationResult<Receipt>.Failure(
                    new BadGateway("Azure Document Intelligence is unavailable."));
            }
            catch (JsonException)
            {
                ct.ThrowIfCancellationRequested();
                return ApplicationResult<Receipt>.Failure(
                    new BadGateway("Azure Document Intelligence returned an invalid response."));
            }
        }

        private static ApplicationResult<Receipt> MapReceipt(AnalyzeResult result)
        {
            if (result.Documents.Count != 1)
                return UnreadableReceipt("The image must contain exactly one recognizable receipt.");

            var fields = result.Documents[0].Fields;
            var itemsField = GetField(fields, "Items");
            if (itemsField?.FieldType != DocumentFieldType.List || itemsField.ValueList.Count == 0)
                return UnreadableReceipt("No receipt items could be recognized.");

            var items = new List<ReceiptItem>(itemsField.ValueList.Count);
            var recognizedFields = new List<DocumentField>(itemsField.ValueList.Count);
            var requiresReview = false;
            var currencies = new HashSet<string>(StringComparer.Ordinal);
            AddCurrency(GetField(fields, "Total"), currencies);

            foreach (var itemField in itemsField.ValueList)
            {
                if (itemField.FieldType != DocumentFieldType.Dictionary)
                {
                    requiresReview = true;
                    continue;
                }

                var itemFields = itemField.ValueDictionary;
                var description = GetField(itemFields, "Description");
                var totalPrice = GetField(itemFields, "TotalPrice");
                var price = GetField(itemFields, "Price");
                AddCurrency(totalPrice, currencies);
                AddCurrency(price, currencies);
                if (description?.FieldType != DocumentFieldType.String
                    || string.IsNullOrWhiteSpace(description.ValueString))
                {
                    requiresReview = true;
                    continue;
                }

                items.Add(new ReceiptItem(
                    description.ValueString.Trim(),
                    TryGetAmount(totalPrice, out var total) ? total : null,
                    GetQuantity(GetField(itemFields, "Quantity")),
                    TryGetAmount(price, out var unitPrice) ? unitPrice : null));
                recognizedFields.Add(itemField);
            }

            if (items.Count == 0)
                return UnreadableReceipt("No receipt items could be recognized.");

            if (currencies.Count > 1)
                return UnreadableReceipt("The receipt contains conflicting currency codes.");

            var currencyCode = currencies.SingleOrDefault();
            items = PolishReceiptLineReconciler.Reconcile(
                items, recognizedFields, GetField(fields, "Total"), currencyCode, result.Content);

            for (var index = 0; index < items.Count; index++)
            {
                var item = items[index];
                if (item.Quantity is <= 0)
                    item = item with { Quantity = null };
                if (item.UnitPrice is < 0)
                    item = item with { UnitPrice = null };

                if (HasConflictingAmounts(item))
                {
                    // Preserve the readable printed total, but do not choose which operand OCR got wrong.
                    item = item with { Quantity = null, UnitPrice = null };
                }

                requiresReview |= item.Total is null || item.Quantity is null || item.UnitPrice is null;
                items[index] = item;
            }

            var totalField = GetField(fields, "Total");
            if (totalField is not null)
            {
                try
                {
                    requiresReview |= !PolishReceiptLineReconciler.TryReadTotal(totalField, result.Content, out var expectedTotal)
                        || items.Any(item => item.Total is null)
                        || items.Sum(item => item.Total) != expectedTotal;
                }
                catch (OverflowException)
                {
                    requiresReview = true;
                }
            }

            var dateField = GetField(fields, "TransactionDate");
            DateOnly? date = dateField?.FieldType == DocumentFieldType.Date
                && dateField.ValueDate is { } transactionDate
                ? DateOnly.FromDateTime(transactionDate.DateTime)
                : null;

            return ApplicationResult<Receipt>.Success(
                new Receipt(items, currencyCode, date, requiresReview));
        }

        private static bool HasConflictingAmounts(ReceiptItem item)
        {
            if (item.Quantity is not { } quantity || item.UnitPrice is not { } price || item.Total is not { } total)
                return false;

            try
            {
                return decimal.Round(checked(quantity * price), 2, MidpointRounding.AwayFromZero) != total;
            }
            catch (OverflowException)
            {
                return true;
            }
        }

        private static DocumentField? GetField(IReadOnlyDictionary<string, DocumentField> fields, string name) =>
            fields.TryGetValue(name, out var field) ? field : null;

        private static bool TryGetAmount(DocumentField? field, out decimal amount)
        {
            amount = default;
            if (field?.FieldType != DocumentFieldType.Currency
                || field.ValueCurrency is not { } currency
                || !double.IsFinite(currency.Amount))
                return false;

            try
            {
                amount = checked((decimal)currency.Amount);
                return true;
            }
            catch (OverflowException)
            {
                return false;
            }
        }

        private static decimal? GetQuantity(DocumentField? field)
        {
            if (field?.FieldType == DocumentFieldType.Int64)
                return field.ValueInt64;

            if (field?.FieldType != DocumentFieldType.Double
                || field.ValueDouble is not { } quantity
                || !double.IsFinite(quantity))
                return null;

            try
            {
                return checked((decimal)quantity);
            }
            catch (OverflowException)
            {
                return null;
            }
        }

        private static void AddCurrency(DocumentField? field, HashSet<string> currencies)
        {
            var code = field?.FieldType == DocumentFieldType.Currency
                ? field.ValueCurrency?.CurrencyCode?.Trim().ToUpperInvariant()
                : null;

            if (code is { Length: 3 } && code.All(character => character is >= 'A' and <= 'Z'))
                currencies.Add(code);
        }

        private static ApplicationResult<Receipt> UnreadableReceipt(string message) =>
            ApplicationResult<Receipt>.Failure(new UnprocessableEntity(message));
    }
}
