using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace CarRentProject.Services;

/// <summary>Claim names used in access tokens, and helpers to read them.</summary>
public static class AuthClaims
{
    public const string Role = "role";

    /// <summary>The signed-in user's id from the token's "sub" claim, or null if missing or malformed.</summary>
    public static int? GetUserId(this ClaimsPrincipal principal) =>
        int.TryParse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : null;
}
