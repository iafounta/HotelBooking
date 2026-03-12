using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.Infrastructure.Persistence.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.CheckInDate)
            .IsRequired();

        builder.Property(b => b.CheckOutDate)
            .IsRequired();

        builder.Property(b => b.TotalPrice)
            .IsRequired()
            .HasColumnType("decimal(10,2)");

        builder.Property(b => b.Status)
            .IsRequired()
            .HasConversion<string>(); // stores "Pending", "Confirmed", "Cancelled"

        builder.Property(b => b.CreatedAt)
            .IsRequired();

        // Ignore computed property — Nights is derived, not stored
        builder.Ignore(b => b.Nights);

        // Relationships are configured on the principal side (Customer, Hotel, HotelRoom)
        // but we define the shortcut FK relationship for HotelId here explicitly
        builder.HasOne(b => b.Hotel)
            .WithMany(h => h.Bookings)
            .HasForeignKey(b => b.HotelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}