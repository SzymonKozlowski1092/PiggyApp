using Azure;
using Azure.AI.DocumentIntelligence;
using PiggyApp.Shared.Abstractions.Services.Ocr.Models;
using PiggyApp.Shared.Abstractions.Services.Ocr.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using System.Text.Json;

namespace PiggyApp.Shared.Integrations.Ocr.Services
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
                var preparedPhoto = ReceiptImagePreparer.Prepare(receiptPhoto, ct);
                ct.ThrowIfCancellationRequested();
                if (preparedPhoto is null)
                    return UnreadableReceipt("The receipt photo could not be prepared for analysis. Try another JPEG or PNG image.");

                var operation = await client.AnalyzeDocumentAsync(
                    WaitUntil.Completed, "prebuilt-receipt", BinaryData.FromBytes(preparedPhoto), ct)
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
            var currencies = new HashSet<string>(StringComparer.Ordinal);
            AddCurrency(GetField(fields, "Total"), currencies);

            foreach (var itemField in itemsField.ValueList)
            {
                if (itemField.FieldType != DocumentFieldType.Dictionary)
                    return UnreadableReceipt("A receipt item could not be recognized.");

                var itemFields = itemField.ValueDictionary;
                var description = GetField(itemFields, "Description");
                var totalPrice = GetField(itemFields, "TotalPrice");
                if (description?.FieldType != DocumentFieldType.String
                    || string.IsNullOrWhiteSpace(description.ValueString)
                    || !TryGetAmount(totalPrice, out var total))
                {
                    return UnreadableReceipt("A receipt item is missing a readable name or total price.");
                }

                var price = GetField(itemFields, "Price");
                items.Add(new ReceiptItem(
                    description.ValueString.Trim(),
                    total,
                    GetQuantity(GetField(itemFields, "Quantity")),
                    TryGetAmount(price, out var unitPrice) ? unitPrice : null));

                AddCurrency(totalPrice, currencies);
                AddCurrency(price, currencies);
            }

            if (currencies.Count > 1)
                return UnreadableReceipt("The receipt contains conflicting currency codes.");

            var currencyCode = currencies.SingleOrDefault();
            items = PolishReceiptLineReconciler.Reconcile(
                items, itemsField.ValueList, GetField(fields, "Total"), currencyCode, result.Content);

            var dateField = GetField(fields, "TransactionDate");
            DateOnly? date = dateField?.FieldType == DocumentFieldType.Date
                && dateField.ValueDate is { } transactionDate
                ? DateOnly.FromDateTime(transactionDate.DateTime)
                : null;

            return ApplicationResult<Receipt>.Success(
                new Receipt(items, currencyCode, date));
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
