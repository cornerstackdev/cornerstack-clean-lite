using Cornerstack.Application.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace Cornerstack.Infrastructure.Identity;

/// <summary>Wraps ASP.NET Core Identity's PBKDF2 hasher (versioned format, salted, rehash-ready).</summary>
public sealed class PasswordHasher : IPasswordHasher
{
    private static readonly PasswordHasher<object> Inner = new();
    private static readonly object Subject = new();

    public string Hash(string password) => Inner.HashPassword(Subject, password);

    public bool Verify(string hash, string password) =>
        Inner.VerifyHashedPassword(Subject, hash, password) != PasswordVerificationResult.Failed;
}
