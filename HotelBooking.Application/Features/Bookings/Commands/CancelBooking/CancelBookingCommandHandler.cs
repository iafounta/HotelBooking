using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using MediatR;

namespace HotelBooking.Application.Features.Bookings.Commands.CancelBooking;

internal sealed class CancelBookingCommandHandler : IRequestHandler<CancelBookingCommand>
{
    private readonly IBookingRepository _bookingRepository;

    public CancelBookingCommandHandler(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async Task Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await _bookingRepository.GetByIdAsync(request.BookingId, cancellationToken)
            ?? throw new BookingNotFoundException(request.BookingId);

        booking.Status = BookingStatus.Cancelled;

        await _bookingRepository.UpdateAsync(booking, cancellationToken);
    }
}