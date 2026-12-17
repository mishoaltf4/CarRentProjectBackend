# CLAUDE.md

Guidance for Claude Code when working in **CarRentProject** — an ASP.NET Core Web API (.NET 10) for car rentals.

## Stack

- **.NET 10**, C# 14, ASP.NET Core Web API (controller-based)
- **EF Core** with `AppDbContext` and code-first migrations
- Nullable reference types and implicit usings **enabled**

## Project layout

Single project, `CarRentProject/`:

```
Controllers/   API endpoints (CarController, WeatherForecastController)
Data/          AppDbContext and EF configuration
Dtos/          request/response shapes (CarDtos.cs)
Migrations/    EF Core migrations — generated, never hand-edited
Models/        entities: Car, CarImage, CarType, Favorite, Rental, Review, User, Enums
Services/      business logic: ICarService / CarService, ServiceResult
Program.cs     host, DI registration, middleware pipeline
```

`WeatherForecastController.cs` and `WeatherForecast.cs` are leftovers from the project template. Delete them rather than extending them.

## Commands

```bash
dotnet restore
dotnet build                               # treat warnings as errors
dotnet run                                 # launch the API
dotnet watch                               # hot reload

dotnet ef migrations add <Name>            # after any Models/ change
dotnet ef database update
dotnet ef migrations remove                # only if not yet applied
```

`CarRentProject.http` holds manual endpoint checks — add a request there for every new endpoint.

## Architecture rules

The flow is **Controller → Service → DbContext**. Keep it that way.

- **Controllers** are thin: bind and validate input, call one service method, map `ServiceResult` to an `IActionResult`. No `AppDbContext`, no LINQ, no business rules in a controller.
- **Services** own the business logic and all data access. Every public service method returns `ServiceResult` / `ServiceResult<T>` instead of throwing for expected failures (not found, conflict, validation).
- **Models** are EF entities. They never leave the service layer.
- **DTOs** are what controllers accept and return. Never accept or return a `Car`, `User`, `Rental` or any other entity directly — it leaks the schema and invites over-posting.
- Register services against their interface (`ICarService`) in `Program.cs`, scoped lifetime.
- New feature areas follow the same shape: `IXService` + `XService` in `Services/`, `XDtos.cs` in `Dtos/`, `XController` in `Controllers/`.

## EF Core

- Configure relationships, keys, indexes and precision in `AppDbContext.OnModelCreating` (or `IEntityTypeConfiguration<T>` classes under `Data/`), not with scattered attributes.
- Any change to a file in `Models/` or to `AppDbContext` requires a new migration in the same change. Never edit a migration that has been applied.
- Use `AsNoTracking()` for read-only queries.
- Project to DTOs inside the query (`.Select(c => new CarDto { ... })`) — do not load full entities and map afterwards.
- Load related data explicitly with `Include`; never rely on lazy loading.
- Always paginate list endpoints; no unbounded `ToListAsync()` on `Cars`, `Rentals` or `Reviews`.
- Validate business invariants (overlapping rental dates, car availability) in the service before saving, not only in the database.

## Conventions

- `PascalCase` types/methods/properties, `camelCase` locals/parameters, `_camelCase` private fields.
- One public type per file, file name matching the type. `CarDtos.cs` is the exception — split it if it keeps growing.
- File-scoped namespaces; `sealed` classes by default; `record` for DTOs.
- Prefer primary constructors for injected dependencies.

### Async

- Every controller action, service method and EF call is async, suffixed `Async`, returning `Task`/`Task<T>`.
- Flow `CancellationToken` from the action through the service into EF (`ToListAsync(ct)`, `SaveChangesAsync(ct)`).
- Never `.Result`, `.Wait()` or `GetAwaiter().GetResult()`.

### Validation and errors

- Validate request DTOs with data annotations plus explicit checks in the service.
- Map results to status codes consistently: `200`/`201` on success, `400` validation, `401`/`403` auth, `404` not found, `409` conflict.
- Return `ProblemDetails` for errors; do not return raw exception messages or stack traces.
- Use `ArgumentNullException.ThrowIfNull` for programmer errors only.

### Logging and configuration

- Inject `ILogger<T>`; use structured templates: `logger.LogInformation("Rental {RentalId} created for car {CarId}", ...)` — never string interpolation.
- Never log connection strings, tokens, or user personal data.
- Connection strings and secrets go in user-secrets locally and environment variables elsewhere — never in `appsettings.json`.

## Testing

No test project exists yet. When adding one: `tests/CarRentProject.Tests`, xUnit, services tested against an in-memory or Testcontainers-backed `AppDbContext`, named `Method_Scenario_ExpectedResult`.

## Do not

- Commit secrets or a real connection string.
- Put EF queries in controllers.
- Return entities from endpoints.
- Change `Models/` without adding a migration.
- Hand-edit files in `Migrations/`.
- Add a NuGet package without asking first.
- Reformat or rename files unrelated to the change at hand.