using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.Bookings.Queries.GetAllBookings;

public class GetAllBookingsQuery : IQuery<IReadOnlyList<BookingDto>>
{
}