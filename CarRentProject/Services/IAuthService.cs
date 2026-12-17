using CarRentProject.Dtos;

namespace CarRentProject.Services;

public interface IAuthService
{
    Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct);
    Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct);
    Task<ServiceResult<UserProfileResponse>> GetProfileAsync(int userId, CancellationToken ct);
}
