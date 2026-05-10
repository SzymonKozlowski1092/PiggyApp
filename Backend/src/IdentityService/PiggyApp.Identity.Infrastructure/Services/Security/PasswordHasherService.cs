using Microsoft.AspNetCore.Identity;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Infrastructure.Services.Security
{
    internal class PasswordHasherService(IPasswordHasher<User> passwordHasher) : IPasswordHasherService
    {
        public string Hash(User user, string password) => passwordHasher.HashPassword(user, password);

        public bool Verify(User user, string passwordHash, string password) => passwordHasher
            .VerifyHashedPassword(user, passwordHash, password) == PasswordVerificationResult.Success ?
            true :
            false;
    }
}
