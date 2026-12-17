using CarRentProject.Data;
using CarRentProject.Dtos;
using CarRentProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarRentProject.Services;

public sealed class AuthService(
    AppDbContext db,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokenService,
    ILogger<AuthService> logger) : IAuthService
{
    // Same message for "no such email" and "wrong password", so emails cannot be probed
    private const string InvalidCredentials = "Invalid email or password.";

    // Verified against when the email is unknown, so both failures take about the same time
    private static readonly Lazy<string> DummyHash = new(() =>
        new PasswordHasher<User>().HashPassword(new User(), Guid.NewGuid().ToString()));

    public async Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        var fullName = request.FullName.Trim();
        var email = NormalizeEmail(request.Email);
        if (fullName.Length == 0)
        {
            return ServiceResult<AuthResponse>.Invalid("Full name cannot be empty.");
        }

        if (await db.Users.AnyAsync(u => u.Email == email, ct))
        {
            return ServiceResult<AuthResponse>.Conflict("An account with this email already exists.");
        }

        var user = new User { FullName = fullName, Email = email, Role = UserRole.Customer };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        logger.LogInformation("User {UserId} registered", user.Id);
        return ServiceResult<AuthResponse>.Ok(CreateAuthResponse(user));
    }

    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var email = NormalizeEmail(request.Email);
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user?.PasswordHash is null)
        {
            passwordHasher.VerifyHashedPassword(new User(), DummyHash.Value, request.Password);
            logger.LogInformation("Login failed: unknown email or no password set");
            return ServiceResult<AuthResponse>.Unauthorized(InvalidCredentials);
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            logger.LogInformation("Login failed for user {UserId}: wrong password", user.Id);
            return ServiceResult<AuthResponse>.Unauthorized(InvalidCredentials);
        }

        // The hash was made with older settings; store it again with the current ones
        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
            await db.SaveChangesAsync(ct);
        }

        logger.LogInformation("User {UserId} logged in", user.Id);
        return ServiceResult<AuthResponse>.Ok(CreateAuthResponse(user));
    }

    public async Task<ServiceResult<UserProfileResponse>> GetProfileAsync(int userId, CancellationToken ct)
    {
        var profile = await db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new UserProfileResponse
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role,
                Title = u.Title,
                AvatarUrl = u.AvatarUrl,
                PhoneNumber = u.PhoneNumber,
                CreatedAt = u.CreatedAt
            })
            .FirstOrDefaultAsync(ct);

        // A valid token for a user that no longer exists is treated as not signed in
        return profile is null
            ? ServiceResult<UserProfileResponse>.Unauthorized("This account no longer exists.")
            : ServiceResult<UserProfileResponse>.Ok(profile);
    }

    private AuthResponse CreateAuthResponse(User user)
    {
        var (token, expiresAt) = tokenService.CreateAccessToken(user);
        return new AuthResponse
        {
            AccessToken = token,
            ExpiresAt = expiresAt,
            User = new UserProfileResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Title = user.Title,
                AvatarUrl = user.AvatarUrl,
                PhoneNumber = user.PhoneNumber,
                CreatedAt = user.CreatedAt
            }
        };
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
