namespace HotelBooking.Domain.Entities;

public class Booking : Abstractions.AbstractEntity
{
    public int CustomerId { get; set; }
    public int HotelId { get; set; }
    public int RoomId { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public decimal TotalPrice { get; set; }
    public Enums.BookingStatus Status { get; set; } = Enums.BookingStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Customer Customer { get; set; } = null!;
    public Hotel Hotel { get; set; } = null!;
    public HotelRoom Room { get; set; } = null!;

    public int Nights => CheckOutDate.DayNumber - CheckInDate.DayNumber;
}