using CarRentProject.Dtos;
using CarRentProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentProject.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    /// <summary>Creates a customer account and signs it in.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        var result = await authService.RegisterAsync(request, ct);
        if (result.Status != ServiceStatus.Success)
        {
            return ToError(result);
        }

        return CreatedAtAction(nameof(GetMeAsync), null, result.Value);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var result = await authService.LoginAsync(request, ct);
        return result.Status == ServiceStatus.Success ? Ok(result.Value) : ToError(result);
    }

    /// <summary>The signed-in user's profile.</summary>
    [HttpGet("me")]
    [Authorize]
    [ActionName(nameof(GetMeAsync))]
    public async Task<ActionResult<UserProfileResponse>> GetMeAsync(CancellationToken ct)
    {
        if (User.GetUserId() is not { } userId)
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized);
        }

        var result = await authService.GetProfileAsync(userId, ct);
        return result.Status == ServiceStatus.Success ? Ok(result.Value) : ToError(result);
    }

    private ActionResult ToError(ServiceResult result) => result.Status switch
    {
        ServiceStatus.Invalid => ValidationProblem(detail: result.Error),
        ServiceStatus.Unauthorized => Problem(detail: result.Error, statusCode: StatusCodes.Status401Unauthorized),
        ServiceStatus.Conflict => Problem(detail: result.Error, statusCode: StatusCodes.Status409Conflict),
        ServiceStatus.NotFound => Problem(statusCode: StatusCodes.Status404NotFound),
        _ => Problem()
    };
}
