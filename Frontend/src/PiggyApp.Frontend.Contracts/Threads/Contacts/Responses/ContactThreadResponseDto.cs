namespace PiggyApp.Frontend.Contracts.Threads.Contacts.Responses
{
    public sealed record ContactThreadResponseDto(
        Guid Id,
        Guid ContactMemberId,
        Guid? ContactUserId,
        string Name,
        bool IsMock,
        bool HasCustomName,
        string CurrencyCode);
}
