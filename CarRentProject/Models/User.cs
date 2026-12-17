namespace CarRentProject.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        /// <summary>Hashed with PasswordHasher; never the plain password.</summary>
        public string? PasswordHash { get; set; }
        /// <summary>New users are customers; admins are promoted by hand in the database.</summary>
        public UserRole Role { get; set; } = UserRole.Customer;
        /// <summary>Shown under the name on reviews, e.g. "CEO at Amazon".</summary>
        public string? Title { get; set; }
        public string? AvatarUrl { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
