using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.Bookings.Queries.GetBookingsByCustomer;

internal sealed class GetBookingsByCustomerQueryHandler : IRequestHandler<GetBookingsByCustomerQuery, IReadOnlyList<BookingDto>>
{
    private readonly IBookingRepository _bookingRepository;

    public GetBookingsByCustomerQueryHandler(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async Task<IReadOnlyList<BookingDto>> Handle(GetBookingsByCustomerQuery request, CancellationToken cancellationToken)
    {
        var bookings = await _bookingRepository.GetByCustomerAsync(request.CustomerId, cancellationToken);

        var result = new List<BookingDto>();

        foreach (var booking in bookings)
        {
            var dto = new BookingDto
            {
                Id = booking.Id,
                CustomerFullName = $"{booking.Customer.FirstName} {booking.Customer.LastName}",
                HotelName = booking.Hotel.Name,
                RoomNumber = booking.Room.RoomNumber,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                Nights = booking.Nights,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status
            };

            result.Add(dto);
        }

        return result;
    }
}