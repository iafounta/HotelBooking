using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.DTOs;

public class BookingDto
{
    public int Id { get; set; }
    public string CustomerFullName { get; set; } = string.Empty;
    public string HotelName { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public int Nights { get; set; }
    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; }
}