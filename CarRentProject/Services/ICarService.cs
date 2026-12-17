using CarRentProject.Dtos;

namespace CarRentProject.Services
{
    public interface ICarService
    {
        Task<List<CarResponse>> GetAllAsync();
        Task<CarResponse?> GetByIdAsync(int id);
        Task<List<CarCardResponse>> GetCardsAsync(CarCardQuery query);
        Task<ServiceResult<CarResponse>> CreateAsync(CarRequest request);
        Task<ServiceResult<CarResponse>> UpdateAsync(int id, CarRequest request);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
