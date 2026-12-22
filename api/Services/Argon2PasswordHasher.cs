namespace api.Services;

using System.Text;
using Geralt;
using Microsoft.AspNetCore.Identity;

// Argon2id is memory-hard and has no public-key maths for a quantum computer to break.
// The stored string carries its own cost settings, so raising them here upgrades each hash at the next login.
public class Argon2PasswordHasher : IPasswordHasher<IdentityUser>
{
    private const int Iterations = 3;
    private const int MemoryBytes = 64 * 1024 * 1024;

    public string HashPassword(IdentityUser user, string password)
    {
        var hash = new char[Argon2id.HashSize];
        Argon2id.ComputeHash(hash, Encoding.UTF8.GetBytes(password), Iterations, MemoryBytes);
        return new string(hash).TrimEnd('\0');
    }

    public PasswordVerificationResult VerifyHashedPassword(IdentityUser user, string hashedPassword, string providedPassword)
    {
        var hash = hashedPassword.ToCharArray();
        if (!Argon2id.VerifyHash(hash, Encoding.UTF8.GetBytes(providedPassword)))
            return PasswordVerificationResult.Failed;
        return Argon2id.NeedsRehash(hash, Iterations, MemoryBytes)
            ? PasswordVerificationResult.SuccessRehashNeeded
            : PasswordVerificationResult.Success;
    }
}
