using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.Infrastructure.Persistence.Configurations;

public class HotelRoomConfiguration : IEntityTypeConfiguration<HotelRoom>
{
    public void Configure(EntityTypeBuilder<HotelRoom> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.RoomNumber)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(r => r.RoomType)
            .IsRequired()
            .HasConversion<string>(); // stores "Single", "Double", "Suite" instead of 0, 1, 2

        builder.Property(r => r.Capacity)
            .IsRequired();

        builder.Property(r => r.PricePerNight)
            .IsRequired()
            .HasColumnType("decimal(10,2)");

        builder.Property(r => r.IsAvailable)
            .IsRequired()
            .HasDefaultValue(true);

        // Unique room number per hotel
        builder.HasIndex(r => new { r.HotelId, r.RoomNumber })
            .IsUnique();

        // One HotelRoom → Many Bookings
        builder.HasMany(r => r.Bookings)
            .WithOne(b => b.Room)
            .HasForeignKey(b => b.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ignore computed property — not stored in DB
        builder.Ignore(r => r.IsAvailable);
    }
}