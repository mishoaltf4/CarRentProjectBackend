namespace CarRentProject.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Description { get; set; } = string.Empty;

        public int CarTypeId { get; set; }
        public CarType? CarType { get; set; }

        /// <summary>Number of seats (2, 4, 6, 8...).</summary>
        public int Capacity { get; set; }
        public SteeringType Steering { get; set; }
        public int FuelCapacityLiters { get; set; }

        /// <summary>Current price per day.</summary>
        public decimal PricePerDay { get; set; }
        /// <summary>Price before the discount (shown struck through), null when there is no discount.</summary>
        public decimal? OriginalPricePerDay { get; set; }

        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<CarImage> Images { get; set; } = new List<CarImage>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
