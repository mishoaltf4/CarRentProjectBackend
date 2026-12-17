namespace CarRentProject.Models
{
    public class Favorite
    {
        public int UserId { get; set; }
        public User? User { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
