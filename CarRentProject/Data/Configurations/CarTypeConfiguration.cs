using CarRentProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarRentProject.Data.Configurations
{
    public class CarTypeConfiguration : IEntityTypeConfiguration<CarType>
    {
        public void Configure(EntityTypeBuilder<CarType> builder)
        {
            builder.Property(t => t.Name).HasMaxLength(50).IsRequired();
            builder.HasIndex(t => t.Name).IsUnique();

            builder.HasData(
                new CarType { Id = 1, Name = "Sport" },
                new CarType { Id = 2, Name = "SUV" },
                new CarType { Id = 3, Name = "MPV" },
                new CarType { Id = 4, Name = "Sedan" },
                new CarType { Id = 5, Name = "Coupe" },
                new CarType { Id = 6, Name = "Hatchback" });
        }
    }
}
