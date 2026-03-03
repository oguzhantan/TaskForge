using Microsoft.AspNetCore.Identity;
using TaskForge.Application.Abstractions;
using TaskForge.Domain.Entities;

namespace TaskForge.Infrastructure.Security;

public class PasswordHasherAdapter : IPasswordHasher
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public string Hash(string password)
    {
        var user = new User("temp", "temp", default);
        return _passwordHasher.HashPassword(user, password);
    }

    public bool Verify(string password, string passwordHash)
    {
        var result = _passwordHasher.VerifyHashedPassword(null!, passwordHash, password);

        return result == PasswordVerificationResult.Success
               || result == PasswordVerificationResult.SuccessRehashNeeded;
    }
}