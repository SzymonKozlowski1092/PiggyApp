namespace PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadMember
{
    public sealed record GetThreadMemberQuery(
        Guid ThreadId,
        Guid ProfileId);
}
