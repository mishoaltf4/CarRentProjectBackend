using CarRentProject.Dtos;

namespace CarRentProject.Services;

public interface ICarTypeService
{
    Task<List<CarTypeResponse>> GetAllAsync(CancellationToken ct);
    Task<ServiceResult<CarTypeResponse>> GetByIdAsync(int id, CancellationToken ct);
    Task<ServiceResult<CarTypeResponse>> CreateAsync(CarTypeRequest request, CancellationToken ct);
    Task<ServiceResult<CarTypeResponse>> UpdateAsync(int id, CarTypeRequest request, CancellationToken ct);
    Task<ServiceResult> DeleteAsync(int id, CancellationToken ct);
}
