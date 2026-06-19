namespace PiggyApp.Threads.Application.Threads.Contacts.Dtos.Responses
{
    public sealed record ContactThreadResponseDto(
        Guid Id,
        Guid ContactUserId,
        string Name,
        bool HasCustomName,
        string CurrencyCode);
}
