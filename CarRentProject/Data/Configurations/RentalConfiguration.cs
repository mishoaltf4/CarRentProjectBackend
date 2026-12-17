using CarRentProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarRentProject.Data.Configurations
{
    public class RentalConfiguration : IEntityTypeConfiguration<Rental>
    {
        public void Configure(EntityTypeBuilder<Rental> builder)
        {
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Rental_Dates", "[DropoffDate] > [PickupDate]");
                t.HasCheckConstraint("CK_Rental_TotalPrice", "[TotalPrice] >= 0");
            });

            builder.Property(r => r.PickupLocation).HasMaxLength(200).IsRequired();
            builder.Property(r => r.DropoffLocation).HasMaxLength(200).IsRequired();
            builder.Property(r => r.PricePerDay).HasPrecision(10, 2);
            builder.Property(r => r.TotalPrice).HasPrecision(10, 2);
            builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

            // Used to check whether a car is free for given dates
            builder.HasIndex(r => new { r.CarId, r.PickupDate, r.DropoffDate });

            // Rental history is kept: a car or user with rentals cannot be deleted
            builder.HasOne(r => r.Car)
                .WithMany(c => c.Rentals)
                .HasForeignKey(r => r.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.User)
                .WithMany(u => u.Rentals)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
