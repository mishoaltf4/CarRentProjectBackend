using CarRentProject.Models;

namespace CarRentProject.Services;

public interface ITokenService
{
    /// <summary>Creates a signed access token for the user, and returns when it expires (UTC).</summary>
    (string Token, DateTime ExpiresAt) CreateAccessToken(User user);
}
