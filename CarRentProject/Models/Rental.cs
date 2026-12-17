namespace CarRentProject.Models
{
    public class Rental
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }

        public string PickupLocation { get; set; } = string.Empty;
        public DateTime PickupDate { get; set; }
        public string DropoffLocation { get; set; } = string.Empty;
        public DateTime DropoffDate { get; set; }

        /// <summary>Price per day copied from the car when booked, so later price changes do not affect it.</summary>
        public decimal PricePerDay { get; set; }
        public decimal TotalPrice { get; set; }
        public RentalStatus Status { get; set; } = RentalStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
