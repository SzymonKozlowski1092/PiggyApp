using PiggyApp.Backend.Integrations.Ocr.Abstractions.Models;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Backend.Integrations.Ocr.Abstractions.Services
{
    public interface IReceiptParser
    {
        Task<ApplicationResult<Receipt>> ParseReceiptAsync(byte[] receiptPhoto, CancellationToken ct);
    }
}
