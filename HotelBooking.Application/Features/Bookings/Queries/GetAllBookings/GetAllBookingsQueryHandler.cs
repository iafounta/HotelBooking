using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.Bookings.Queries.GetAllBookings;

internal sealed class GetAllBookingsQueryHandler
    : IRequestHandler<GetAllBookingsQuery, IReadOnlyList<BookingDto>>
{
    private readonly IBookingRepository _bookingRepository;

    public GetAllBookingsQueryHandler(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async Task<IReadOnlyList<BookingDto>> Handle(
        GetAllBookingsQuery request, CancellationToken cancellationToken)
    {
        var bookings = await _bookingRepository.GetAllAsync(cancellationToken);

        var result = new List<BookingDto>();

        foreach (var booking in bookings)
        {
            result.Add(new BookingDto
            {
                Id = booking.Id,
                CustomerFullName = $"{booking.Customer?.FirstName} {booking.Customer?.LastName}",
                HotelName = booking.Hotel?.Name ?? string.Empty,
                RoomNumber = booking.Room?.RoomNumber ?? string.Empty,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                Nights = booking.Nights,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status
            });
        }

        return result;
    }
}