namespace PiggyApp.Threads.Application.Abstractions.Persistance
{
    public sealed class PersistenceConflictException : Exception
    {
        public PersistenceConflictException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
