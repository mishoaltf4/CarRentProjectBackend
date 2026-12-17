using System.ComponentModel.DataAnnotations;
using CarRentProject.Models;

namespace CarRentProject.Dtos
{
    /// <summary>Body for creating (POST) and updating (PUT) a car.</summary>
    public class CarRequest : IValidatableObject
    {
        [Required, StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Model { get; set; } = string.Empty;

        [Range(1900, 2100)]
        public int Year { get; set; }

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CarTypeId { get; set; }

        [Range(1, 20)]
        public int Capacity { get; set; }

        public SteeringType Steering { get; set; }

        [Range(0, 500)]
        public int FuelCapacityLiters { get; set; }

        [Range(typeof(decimal), "0", "99999999")]
        public decimal PricePerDay { get; set; }

        [Range(typeof(decimal), "0", "99999999")]
        public decimal? OriginalPricePerDay { get; set; }

        public bool IsAvailable { get; set; } = true;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (OriginalPricePerDay is not null && OriginalPricePerDay <= PricePerDay)
            {
                yield return new ValidationResult(
                    "OriginalPricePerDay must be higher than PricePerDay (it is the price before the discount).",
                    [nameof(OriginalPricePerDay)]);
            }
        }
    }

    /// <summary>Small version of a car for list pages (the car card).</summary>
    public class CarCardResponse
    {
        public int Id { get; set; }
        /// <summary>Brand + model, e.g. "Nissan GT-R".</summary>
        public string Name { get; set; } = string.Empty;
        public string CarType { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int FuelCapacityLiters { get; set; }
        public SteeringType Steering { get; set; }
        public int Capacity { get; set; }
        public decimal PricePerDay { get; set; }
        public decimal? OriginalPricePerDay { get; set; }
        public bool IsAvailable { get; set; }
    }

    /// <summary>Optional filters for GET /api/car/cards, matching the sidebar filters.</summary>
    public class CarCardQuery
    {
        /// <summary>Car type ids to include, e.g. ?carTypeIds=1&amp;carTypeIds=2. Empty means all types.</summary>
        public List<int> CarTypeIds { get; set; } = [];

        /// <summary>Seat counts to include, e.g. ?capacities=2&amp;capacities=8. 8 means "8 or more".</summary>
        public List<int> Capacities { get; set; } = [];

        [Range(typeof(decimal), "0", "99999999")]
        public decimal? MaxPrice { get; set; }

        /// <summary>Text search in brand and model.</summary>
        [StringLength(100)]
        public string? Search { get; set; }

        public bool OnlyAvailable { get; set; }

        /// <summary>Order: "recent" (newest first), "price" (cheapest first), "priceDesc". Default is by id.</summary>
        public string? SortBy { get; set; }

        /// <summary>Maximum number of cards, e.g. 4 for the "Recent Car" row.</summary>
        [Range(1, 100)]
        public int? Take { get; set; }
    }

    /// <summary>What the API returns for a car.</summary>
    public class CarResponse
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Description { get; set; } = string.Empty;
        public int CarTypeId { get; set; }
        public string CarType { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public SteeringType Steering { get; set; }
        public int FuelCapacityLiters { get; set; }
        public decimal PricePerDay { get; set; }
        public decimal? OriginalPricePerDay { get; set; }
        public bool IsAvailable { get; set; }
        public string? MainImageUrl { get; set; }
        /// <summary>All image urls of the car, main image first, then by sort order.</summary>
        public List<string> ImageUrls { get; set; } = [];
        public double? AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
