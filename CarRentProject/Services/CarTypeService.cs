using System.Linq.Expressions;
using CarRentProject.Data;
using CarRentProject.Dtos;
using CarRentProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CarRentProject.Services;

public sealed class CarTypeService(AppDbContext db, ILogger<CarTypeService> logger) : ICarTypeService
{
    // Translated to SQL by EF Core, so only the needed columns are read
    private static readonly Expression<Func<CarType, CarTypeResponse>> ToResponse = t => new CarTypeResponse
    {
        Id = t.Id,
        Name = t.Name,
        CarCount = t.Cars.Count
    };

    // Car types are a small, fixed-size lookup list (Sport, SUV, ...), so no pagination is needed
    public Task<List<CarTypeResponse>> GetAllAsync(CancellationToken ct) =>
        db.CarTypes.AsNoTracking().OrderBy(t => t.Name).Select(ToResponse).ToListAsync(ct);

    public async Task<ServiceResult<CarTypeResponse>> GetByIdAsync(int id, CancellationToken ct)
    {
        var carType = await FindResponseAsync(id, ct);
        return carType is null
            ? ServiceResult<CarTypeResponse>.NotFound()
            : ServiceResult<CarTypeResponse>.Ok(carType);
    }

    public async Task<ServiceResult<CarTypeResponse>> CreateAsync(CarTypeRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        if (name.Length == 0)
        {
            return ServiceResult<CarTypeResponse>.Invalid("Name cannot be empty.");
        }

        if (await NameTakenAsync(name, exceptId: null, ct))
        {
            return ServiceResult<CarTypeResponse>.Conflict($"A car type named '{name}' already exists.");
        }

        var carType = new CarType { Name = name };
        db.CarTypes.Add(carType);
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Car type {CarTypeId} created", carType.Id);
        return ServiceResult<CarTypeResponse>.Ok((await FindResponseAsync(carType.Id, ct))!);
    }

    public async Task<ServiceResult<CarTypeResponse>> UpdateAsync(int id, CarTypeRequest request, CancellationToken ct)
    {
        var carType = await db.CarTypes.FindAsync([id], ct);
        if (carType is null)
        {
            return ServiceResult<CarTypeResponse>.NotFound();
        }

        var name = request.Name.Trim();
        if (name.Length == 0)
        {
            return ServiceResult<CarTypeResponse>.Invalid("Name cannot be empty.");
        }

        if (await NameTakenAsync(name, exceptId: id, ct))
        {
            return ServiceResult<CarTypeResponse>.Conflict($"A car type named '{name}' already exists.");
        }

        carType.Name = name;
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Car type {CarTypeId} renamed", id);
        return ServiceResult<CarTypeResponse>.Ok((await FindResponseAsync(id, ct))!);
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct)
    {
        var carType = await db.CarTypes.FindAsync([id], ct);
        if (carType is null)
        {
            return ServiceResult.NotFound();
        }

        // Cars must always have a type, so a type in use cannot be deleted
        if (await db.Cars.AnyAsync(c => c.CarTypeId == id, ct))
        {
            return ServiceResult.Conflict("This car type is used by cars and cannot be deleted.");
        }

        db.CarTypes.Remove(carType);
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Car type {CarTypeId} deleted", id);
        return ServiceResult.Ok();
    }

    private Task<CarTypeResponse?> FindResponseAsync(int id, CancellationToken ct) =>
        db.CarTypes.AsNoTracking().Where(t => t.Id == id).Select(ToResponse).FirstOrDefaultAsync(ct);

    // The unique index on Name also guards this; checking first gives a clean 409 instead of a DB error
    private Task<bool> NameTakenAsync(string name, int? exceptId, CancellationToken ct) =>
        db.CarTypes.AnyAsync(t => t.Name == name && t.Id != exceptId, ct);
}
