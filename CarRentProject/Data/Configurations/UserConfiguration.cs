using CarRentProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarRentProject.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            builder.Property(u => u.Email).HasMaxLength(256).IsRequired();
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.PasswordHash).HasMaxLength(500);
            // Stored as text ("Customer"/"Admin") so the column is readable when promoting admins by hand
            builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20)
                .HasDefaultValue(UserRole.Customer).HasSentinel(UserRole.Customer);
            builder.Property(u => u.Title).HasMaxLength(100);
            builder.Property(u => u.AvatarUrl).HasMaxLength(500);
            builder.Property(u => u.PhoneNumber).HasMaxLength(30);
        }
    }
}
