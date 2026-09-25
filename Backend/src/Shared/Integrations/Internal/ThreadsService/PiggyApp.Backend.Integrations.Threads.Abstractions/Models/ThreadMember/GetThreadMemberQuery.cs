namespace PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember
{
    public sealed record GetThreadMemberQuery(
        Guid ThreadId,
        Guid ProfileId);
}
