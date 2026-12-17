using CarRentProject.Dtos;
using CarRentProject.Services;
using CarRentProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController(ICarService carService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarResponse>>> GetAll() =>
            Ok(await carService.GetAllAsync());

        /// <summary>Car cards for list pages, with optional filters.</summary>
        [HttpGet("cards")]
        public async Task<ActionResult<IEnumerable<CarCardResponse>>> GetCards([FromQuery] CarCardQuery query) =>
            Ok(await carService.GetCardsAsync(query));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CarResponse>> GetById(int id)
        {
            var car = await carService.GetByIdAsync(id);
            return car is null ? NotFound() : Ok(car);
        }

        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<ActionResult<CarResponse>> Create(CarRequest request)
        {
            var result = await carService.CreateAsync(request);
            if (result.Status != ServiceStatus.Success)
            {
                return ToError(result);
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<ActionResult<CarResponse>> Update(int id, CarRequest request)
        {
            var result = await carService.UpdateAsync(id, request);
            return result.Status == ServiceStatus.Success ? Ok(result.Value) : ToError(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> DeleteById(int id)
        {
            var result = await carService.DeleteAsync(id);
            return result.Status == ServiceStatus.Success ? NoContent() : ToError(result);
        }

        private ActionResult ToError(ServiceResult result) => result.Status switch
        {
            ServiceStatus.NotFound => NotFound(),
            ServiceStatus.Invalid => ValidationProblem(detail: result.Error),
            ServiceStatus.Conflict => Problem(detail: result.Error, statusCode: StatusCodes.Status409Conflict),
            _ => Problem()
        };
    }
}
