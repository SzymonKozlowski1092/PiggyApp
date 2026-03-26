using PiggyApp.Domain.Entities;

namespace PiggyApp.Application.Abstractions.Security
{
    public interface IPasswordHasherService
    {
        string Hash(User user, string password);
        bool Verify(User user, string passwordHash, string password);
    }
}
