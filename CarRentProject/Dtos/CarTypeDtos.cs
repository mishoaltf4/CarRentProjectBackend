using System.ComponentModel.DataAnnotations;

namespace CarRentProject.Dtos;

/// <summary>Body for creating (POST) and renaming (PUT) a car type.</summary>
public sealed record CarTypeRequest
{
    [Required, StringLength(50)]
    public string Name { get; init; } = string.Empty;
}

/// <summary>A car type, with how many cars use it (for the sidebar filter, e.g. "Sport (10)").</summary>
public sealed record CarTypeResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int CarCount { get; init; }
}
