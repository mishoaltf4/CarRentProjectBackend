using CarRentProject.Dtos;
using CarRentProject.Services;
using CarRentProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentProject.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class CarTypeController(ICarTypeService carTypeService) : ControllerBase
{
    /// <summary>All car types with their car counts, ordered by name.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarTypeResponse>>> GetAllAsync(CancellationToken ct) =>
        Ok(await carTypeService.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    [ActionName(nameof(GetByIdAsync))]
    public async Task<ActionResult<CarTypeResponse>> GetByIdAsync(int id, CancellationToken ct)
    {
        var result = await carTypeService.GetByIdAsync(id, ct);
        return result.Status == ServiceStatus.Success ? Ok(result.Value) : ToError(result);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<CarTypeResponse>> CreateAsync(CarTypeRequest request, CancellationToken ct)
    {
        var result = await carTypeService.CreateAsync(request, ct);
        if (result.Status != ServiceStatus.Success)
        {
            return ToError(result);
        }

        return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<CarTypeResponse>> UpdateAsync(int id, CarTypeRequest request, CancellationToken ct)
    {
        var result = await carTypeService.UpdateAsync(id, request, ct);
        return result.Status == ServiceStatus.Success ? Ok(result.Value) : ToError(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken ct)
    {
        var result = await carTypeService.DeleteAsync(id, ct);
        return result.Status == ServiceStatus.Success ? NoContent() : ToError(result);
    }

    private ActionResult ToError(ServiceResult result) => result.Status switch
    {
        ServiceStatus.NotFound => Problem(statusCode: StatusCodes.Status404NotFound),
        ServiceStatus.Invalid => ValidationProblem(detail: result.Error),
        ServiceStatus.Conflict => Problem(detail: result.Error, statusCode: StatusCodes.Status409Conflict),
        _ => Problem()
    };
}
