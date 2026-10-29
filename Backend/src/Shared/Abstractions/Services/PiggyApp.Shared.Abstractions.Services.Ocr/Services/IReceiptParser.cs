using PiggyApp.Shared.Abstractions.Services.Ocr.Models;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Shared.Abstractions.Services.Ocr.Services
{
    public interface IReceiptParser
    {
        Task<ApplicationResult<Receipt>> ParseReceiptAsync(byte[] receiptPhoto, CancellationToken ct);
    }
}
