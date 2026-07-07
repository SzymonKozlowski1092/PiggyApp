namespace PiggyApp.Frontend.Contracts.Threads.Contacts.Responses
{
    public sealed record ContactThreadResponseDto(
        Guid Id,
        Guid ContactUserId,
        string Name,
        bool HasCustomName,
        string CurrencyCode);
}
