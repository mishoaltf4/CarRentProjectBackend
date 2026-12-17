using System.Linq.Expressions;
using CarRentProject.Data;
using CarRentProject.Dtos;
using CarRentProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CarRentProject.Services
{
    public class CarService(AppDbContext db) : ICarService
    {
        // Translated to SQL by EF Core, so only the needed columns are read
        private static readonly Expression<Func<Car, CarResponse>> ToResponse = c => new CarResponse
        {
            Id = c.Id,
            Brand = c.Brand,
            Model = c.Model,
            Year = c.Year,
            Description = c.Description,
            CarTypeId = c.CarTypeId,
            CarType = c.CarType!.Name,
            Capacity = c.Capacity,
            Steering = c.Steering,
            FuelCapacityLiters = c.FuelCapacityLiters,
            PricePerDay = c.PricePerDay,
            OriginalPricePerDay = c.OriginalPricePerDay,
            IsAvailable = c.IsAvailable,
            MainImageUrl = c.Images
                .OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder)
                .Select(i => i.Url)
                .FirstOrDefault(),
            ImageUrls = c.Images
                .OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder)
                .Select(i => i.Url)
                .ToList(),
            AverageRating = c.Reviews.Average(r => (double?)r.Rating),
            ReviewCount = c.Reviews.Count,
            CreatedAt = c.CreatedAt
        };

        public Task<List<CarResponse>> GetAllAsync() =>
            db.Cars.AsNoTracking().OrderBy(c => c.Id).Select(ToResponse).ToListAsync();

        public Task<CarResponse?> GetByIdAsync(int id) =>
            db.Cars.AsNoTracking().Where(c => c.Id == id).Select(ToResponse).FirstOrDefaultAsync();

        public Task<List<CarCardResponse>> GetCardsAsync(CarCardQuery query)
        {
            var cars = db.Cars.AsNoTracking();

            if (query.CarTypeIds.Count > 0)
            {
                cars = cars.Where(c => query.CarTypeIds.Contains(c.CarTypeId));
            }

            if (query.Capacities.Count > 0)
            {
                // The "8 or More" checkbox is sent as 8
                var exact = query.Capacities.Where(n => n < 8).ToList();
                var eightOrMore = query.Capacities.Any(n => n >= 8);
                cars = cars.Where(c => exact.Contains(c.Capacity) || (eightOrMore && c.Capacity >= 8));
            }

            if (query.MaxPrice is not null)
            {
                cars = cars.Where(c => c.PricePerDay <= query.MaxPrice);
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();
                cars = cars.Where(c => (c.Brand + " " + c.Model).Contains(search));
            }

            if (query.OnlyAvailable)
            {
                cars = cars.Where(c => c.IsAvailable);
            }

            cars = query.SortBy?.ToLowerInvariant() switch
            {
                "recent" => cars.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id),
                "price" => cars.OrderBy(c => c.PricePerDay).ThenBy(c => c.Id),
                "pricedesc" => cars.OrderByDescending(c => c.PricePerDay).ThenBy(c => c.Id),
                _ => cars.OrderBy(c => c.Id)
            };

            if (query.Take is not null)
            {
                cars = cars.Take(query.Take.Value);
            }

            return cars.Select(c => new CarCardResponse
            {
                Id = c.Id,
                Name = c.Brand + " " + c.Model,
                CarType = c.CarType!.Name,
                ImageUrl = c.Images
                    .OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault(),
                FuelCapacityLiters = c.FuelCapacityLiters,
                Steering = c.Steering,
                Capacity = c.Capacity,
                PricePerDay = c.PricePerDay,
                OriginalPricePerDay = c.OriginalPricePerDay,
                IsAvailable = c.IsAvailable
            }).ToListAsync();
        }

        public async Task<ServiceResult<CarResponse>> CreateAsync(CarRequest request)
        {
            if (!await CarTypeExists(request.CarTypeId))
            {
                return ServiceResult<CarResponse>.Invalid($"Car type {request.CarTypeId} does not exist.");
            }

            var car = new Car();
            Apply(request, car);
            db.Cars.Add(car);
            await db.SaveChangesAsync();

            return ServiceResult<CarResponse>.Ok((await GetByIdAsync(car.Id))!);
        }

        public async Task<ServiceResult<CarResponse>> UpdateAsync(int id, CarRequest request)
        {
            var car = await db.Cars.FindAsync(id);
            if (car is null)
            {
                return ServiceResult<CarResponse>.NotFound();
            }

            if (!await CarTypeExists(request.CarTypeId))
            {
                return ServiceResult<CarResponse>.Invalid($"Car type {request.CarTypeId} does not exist.");
            }

            Apply(request, car);
            await db.SaveChangesAsync();

            return ServiceResult<CarResponse>.Ok((await GetByIdAsync(id))!);
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var car = await db.Cars.FindAsync(id);
            if (car is null)
            {
                return ServiceResult.NotFound();
            }

            // Rental history is kept, so a car with rentals cannot be deleted
            if (await db.Rentals.AnyAsync(r => r.CarId == id))
            {
                return ServiceResult.Conflict("This car has rentals and cannot be deleted.");
            }

            db.Cars.Remove(car);
            await db.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        private Task<bool> CarTypeExists(int carTypeId) =>
            db.CarTypes.AnyAsync(t => t.Id == carTypeId);

        private static void Apply(CarRequest request, Car car)
        {
            car.Brand = request.Brand.Trim();
            car.Model = request.Model.Trim();
            car.Year = request.Year;
            car.Description = request.Description.Trim();
            car.CarTypeId = request.CarTypeId;
            car.Capacity = request.Capacity;
            car.Steering = request.Steering;
            car.FuelCapacityLiters = request.FuelCapacityLiters;
            car.PricePerDay = request.PricePerDay;
            car.OriginalPricePerDay = request.OriginalPricePerDay;
            car.IsAvailable = request.IsAvailable;
        }
    }
}
