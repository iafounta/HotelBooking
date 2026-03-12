using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.Bookings.Queries.GetBookingById;

internal sealed class GetBookingByIdQueryHandler : IRequestHandler<GetBookingByIdQuery, BookingDto>
{
    private readonly IBookingRepository _bookingRepository;

    public GetBookingByIdQueryHandler(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async Task<BookingDto> Handle(GetBookingByIdQuery request, CancellationToken cancellationToken)
    {
        var booking = await _bookingRepository.GetWithDetailsAsync(request.BookingId, cancellationToken)
            ?? throw new BookingNotFoundException(request.BookingId);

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

        return dto;
    }
}