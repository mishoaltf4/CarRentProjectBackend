using System.ComponentModel.DataAnnotations;

namespace CarRentProject.Services;

/// <summary>
/// The "Jwt" configuration section. Issuer, audience and lifetime live in appsettings.json;
/// SigningKey comes from user-secrets locally and an environment variable (Jwt__SigningKey) elsewhere.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    /// <summary>At least 32 characters, as HMAC-SHA256 needs a 256-bit key.</summary>
    [Required, MinLength(32)]
    public string SigningKey { get; init; } = string.Empty;

    [Range(1, 1440)]
    public int AccessTokenMinutes { get; init; } = 15;
}
