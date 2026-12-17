using CarRentProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarRentProject.Data.Configurations
{
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Car_Capacity", "[Capacity] > 0");
                t.HasCheckConstraint("CK_Car_PricePerDay", "[PricePerDay] >= 0");
            });

            builder.Property(c => c.Brand).HasMaxLength(50).IsRequired();
            builder.Property(c => c.Model).HasMaxLength(100).IsRequired();
            builder.Property(c => c.Description).HasMaxLength(1000);
            builder.Property(c => c.Steering).HasConversion<string>().HasMaxLength(20);
            builder.Property(c => c.PricePerDay).HasPrecision(10, 2);
            builder.Property(c => c.OriginalPricePerDay).HasPrecision(10, 2);

            // Indexes for the filters on the list page
            builder.HasIndex(c => c.Capacity);
            builder.HasIndex(c => c.PricePerDay);

            builder.HasOne(c => c.CarType)
                .WithMany(t => t.Cars)
                .HasForeignKey(c => c.CarTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            var seeded = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new Car { Id = 1, Brand = "Toyota", Model = "Prius", Year = 2019, CarTypeId = 6, Capacity = 4, Steering = SteeringType.Automatic, FuelCapacityLiters = 43, PricePerDay = 60m, IsAvailable = true, CreatedAt = seeded,
                    Description = "Economical hybrid hatchback, ideal for city driving." },
                new Car { Id = 2, Brand = "BMW", Model = "X5", Year = 2021, CarTypeId = 2, Capacity = 6, Steering = SteeringType.Automatic, FuelCapacityLiters = 83, PricePerDay = 150m, IsAvailable = true, CreatedAt = seeded,
                    Description = "Spacious luxury SUV with plenty of room for family trips." },
                new Car { Id = 3, Brand = "Honda", Model = "Fit", Year = 2018, CarTypeId = 6, Capacity = 4, Steering = SteeringType.Manual, FuelCapacityLiters = 40, PricePerDay = 45m, IsAvailable = false, CreatedAt = seeded,
                    Description = "Compact and practical hatchback with low fuel consumption." },
                new Car { Id = 4, Brand = "Mercedes-Benz", Model = "E-Class", Year = 2022, CarTypeId = 4, Capacity = 4, Steering = SteeringType.Automatic, FuelCapacityLiters = 66, PricePerDay = 180m, IsAvailable = true, CreatedAt = seeded,
                    Description = "Executive sedan combining comfort and refined performance." },
                new Car { Id = 5, Brand = "Nissan", Model = "GT-R", Year = 2022, CarTypeId = 1, Capacity = 2, Steering = SteeringType.Manual, FuelCapacityLiters = 70, PricePerDay = 80m, OriginalPricePerDay = 100m, IsAvailable = true, CreatedAt = seeded,
                    Description = "NISMO has become the embodiment of Nissan's outstanding performance, inspired by the most unforgiving proving ground, the \"race track\"." });
        }
    }
}
