using System.ComponentModel.DataAnnotations;

namespace Cornerstack.Infrastructure.Identity;

public sealed class JwtOptions
{
    public const string Section = "Jwt";

    [Required, MinLength(1)] public string Issuer { get; set; } = "cornerstack";
    [Required, MinLength(1)] public string Audience { get; set; } = "cornerstack-api";

    /// <summary>HMAC signing key. At least 32 characters. Supply via user-secrets, env var or a vault; never commit it.</summary>
    [Required, MinLength(32)] public string SigningKey { get; set; } = string.Empty;

    [Range(1, 60)] public int AccessTokenMinutes { get; set; } = 15;
}
