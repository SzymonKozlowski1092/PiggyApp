namespace PiggyApp.Threads.Domain.Entities
{
    public class ThreadType
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = null!; //Uniqe
        public int InviteCodeMaxUses { get; private set; }
    }
}
