using HotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.Infrastructure.Persistence.Configurations;

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.HasKey(h => h.Id);

        builder.Property(h => h.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(h => h.Address)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(h => h.City)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(h => h.Country)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(h => h.StarRating)
            .IsRequired();

        builder.Property(h => h.Phone)
            .HasMaxLength(20);

        builder.Property(h => h.Email)
            .HasMaxLength(100);

        // One Hotel → Many Rooms
        builder.HasMany(h => h.Rooms)
            .WithOne(r => r.Hotel)
            .HasForeignKey(r => r.HotelId)
            .OnDelete(DeleteBehavior.Cascade);

        // One Hotel → Many Bookings (via shortcut FK)
        builder.HasMany(h => h.Bookings)
            .WithOne(b => b.Hotel)
            .HasForeignKey(b => b.HotelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}