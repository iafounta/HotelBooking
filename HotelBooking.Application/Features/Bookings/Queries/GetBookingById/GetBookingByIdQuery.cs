using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.Bookings.Queries.GetBookingById;

public class GetBookingByIdQuery : IQuery<BookingDto>
{
    public int BookingId { get; set; }
}