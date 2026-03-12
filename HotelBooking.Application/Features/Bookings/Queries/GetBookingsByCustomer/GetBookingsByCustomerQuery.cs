using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.Bookings.Queries.GetBookingsByCustomer;

public class GetBookingsByCustomerQuery : IQuery<IReadOnlyList<BookingDto>>
{
    public int CustomerId { get; set; }
}