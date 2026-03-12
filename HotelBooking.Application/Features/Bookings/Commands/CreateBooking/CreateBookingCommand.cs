using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.Bookings.Commands.CreateBooking;

public class CreateBookingCommand : ICommand<BookingDto>
{
    public int CustomerId { get; set; }
    public int HotelId { get; set; }
    public int RoomId { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
}