using HotelBooking.Domain.Enums;

namespace HotelBooking.Domain.Entities;

public class HotelRoom : Abstractions.AbstractEntity
{
    public int HotelId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public RoomType RoomType { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
    public bool IsAvailable { get; set; } = true;

    // Navigation
    public Hotel Hotel { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}