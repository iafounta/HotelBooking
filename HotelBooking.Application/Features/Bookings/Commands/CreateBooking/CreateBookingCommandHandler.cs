using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using MediatR;

namespace HotelBooking.Application.Features.Bookings.Commands.CreateBooking;

internal sealed class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, BookingDto>
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IHotelRoomRepository _roomRepository;
    private readonly ICustomerRepository _customerRepository;

    public CreateBookingCommandHandler(
        IBookingRepository bookingRepository,
        IHotelRoomRepository roomRepository,
        ICustomerRepository customerRepository)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
        _customerRepository = customerRepository;
    }

    public async Task<BookingDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new CustomerNotFoundException(request.CustomerId);

        var room = await _roomRepository.GetByIdAsync(request.RoomId, cancellationToken)
            ?? throw new HotelRoomNotFoundException(request.RoomId);

        var hasOverlap = await _bookingRepository.HasOverlappingBookingAsync(
            request.RoomId, request.CheckInDate, request.CheckOutDate, cancellationToken);

        if (hasOverlap)
            throw new RoomNotAvailableException(request.RoomId, request.CheckInDate, request.CheckOutDate);

        int nights = request.CheckOutDate.DayNumber - request.CheckInDate.DayNumber;
        decimal totalPrice = nights * room.PricePerNight;

        var booking = new Booking
        {
            CustomerId = request.CustomerId,
            HotelId = request.HotelId,
            RoomId = request.RoomId,
            CheckInDate = request.CheckInDate,
            CheckOutDate = request.CheckOutDate,
            TotalPrice = totalPrice,
            Status = BookingStatus.Confirmed
        };

        await _bookingRepository.AddAsync(booking, cancellationToken);

        var dto = new BookingDto
        {
            Id = booking.Id,
            CustomerFullName = $"{customer.FirstName} {customer.LastName}",
            HotelName = room.Hotel?.Name ?? string.Empty,
            RoomNumber = room.RoomNumber,
            CheckInDate = booking.CheckInDate,
            CheckOutDate = booking.CheckOutDate,
            Nights = nights,
            TotalPrice = totalPrice,
            Status = booking.Status
        };

        return dto;
    }
}