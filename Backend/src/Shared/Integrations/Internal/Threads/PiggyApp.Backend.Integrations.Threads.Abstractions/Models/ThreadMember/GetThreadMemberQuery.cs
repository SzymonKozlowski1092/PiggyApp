namespace PiggyApp.Backend.Integrations.Threads.Abstractions.Models.ThreadMember
{
    public sealed record GetThreadMemberQuery(
        Guid ThreadId,
        Guid ProfileId);
}
