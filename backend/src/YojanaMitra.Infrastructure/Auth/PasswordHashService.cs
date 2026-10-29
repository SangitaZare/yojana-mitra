using Microsoft.AspNetCore.Identity;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Auth;

/// <summary>Wraps ASP.NET Core Identity's PasswordHasher (PBKDF2 with salt and many iterations).</summary>
public class PasswordHashService : IPasswordHashService
{
    private static readonly PasswordHasher<User> Hasher = new();
    private static readonly User DummyUser = new();
    private static readonly string DummyHash = Hasher.HashPassword(DummyUser, Guid.NewGuid().ToString());

    public string Hash(User user, string password) => Hasher.HashPassword(user, password);

    public bool Verify(User? user, string password)
    {
        if (user is null)
        {
            // Spend the same time as a real check, then fail.
            Hasher.VerifyHashedPassword(DummyUser, DummyHash, password);
            return false;
        }

        return Hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
    }
}
