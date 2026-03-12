using HotelBooking.Domain.Abstractions;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Domain.Entities;

public interface IBookingRepository : IRepository<Booking>
{
    Task<IReadOnlyList<Booking>> GetByCustomerAsync(int customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetByHotelAsync(int hotelId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetByStatusAsync(BookingStatus status, CancellationToken cancellationToken = default);
    Task<bool> HasOverlappingBookingAsync(int roomId, DateOnly checkIn, DateOnly checkOut, CancellationToken cancellationToken = default);

    Task<Booking?> GetWithDetailsAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
}