using System.ComponentModel.DataAnnotations;
using CarRentProject.Models;

namespace CarRentProject.Dtos;

/// <summary>Body for POST /api/auth/register.</summary>
public sealed record RegisterRequest
{
    [Required, StringLength(100)]
    public string FullName { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; init; } = string.Empty;
}

/// <summary>Body for POST /api/auth/login.</summary>
public sealed record LoginRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Password { get; init; } = string.Empty;
}

/// <summary>Returned by register and login. Send AccessToken as "Authorization: Bearer &lt;token&gt;".</summary>
public sealed record AuthResponse
{
    public string AccessToken { get; init; } = string.Empty;
    /// <summary>When the token stops working (UTC). After this, log in again.</summary>
    public DateTime ExpiresAt { get; init; }
    public UserProfileResponse User { get; init; } = new();
}

/// <summary>The signed-in user's own profile.</summary>
public sealed record UserProfileResponse
{
    public int Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public UserRole Role { get; init; }
    public string? Title { get; init; }
    public string? AvatarUrl { get; init; }
    public string? PhoneNumber { get; init; }
    public DateTime CreatedAt { get; init; }
}
