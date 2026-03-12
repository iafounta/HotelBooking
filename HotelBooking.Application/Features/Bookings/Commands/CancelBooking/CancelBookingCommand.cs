using HotelBooking.Application.Abstractions;

namespace HotelBooking.Application.Features.Bookings.Commands.CancelBooking;

public class CancelBookingCommand : ICommand
{
    public int BookingId { get; set; }
}