using Cornerstack.Domain.Common;

namespace Cornerstack.Domain.Users;

public sealed class User : Entity
{
    private User() { }

    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    public static User Create(string email, string passwordHash, DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.", nameof(email));
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("Password hash is required.", nameof(passwordHash));
        return new User { Email = Normalize(email), PasswordHash = passwordHash, CreatedAtUtc = utcNow };
    }

    public static string Normalize(string email) => email.Trim().ToLowerInvariant();

    public void ChangePasswordHash(string newHash) => PasswordHash = newHash;
}
