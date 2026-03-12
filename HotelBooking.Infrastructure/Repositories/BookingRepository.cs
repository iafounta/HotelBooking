using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Repositories;

public class BookingRepository : BaseRepository<Booking>, IBookingRepository
{
    public BookingRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Booking>> GetByCustomerAsync(
        int customerId, CancellationToken ct = default)
    {
        return await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Hotel)
            .Include(b => b.Room)
            .Where(b => b.CustomerId == customerId)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Booking>> GetByHotelAsync(
        int hotelId, CancellationToken ct = default)
    {
        return await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Hotel)
            .Include(b => b.Room)
            .Where(b => b.HotelId == hotelId)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Booking>> GetByStatusAsync(
        BookingStatus status, CancellationToken ct = default)
    {
        return await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Hotel)
            .Include(b => b.Room)
            .Where(b => b.Status == status)
            .ToListAsync(ct);
    }

    public async Task<Booking?> GetWithDetailsAsync(
        int bookingId, CancellationToken ct = default)
    {
        return await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Hotel)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == bookingId, ct);
    }

    public async Task<IReadOnlyList<Booking>> GetByDateRangeAsync(
        DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        return await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Hotel)
            .Include(b => b.Room)
            .Where(b => b.CheckInDate >= from && b.CheckOutDate <= to)
            .ToListAsync(ct);
    }

    public async Task<bool> HasOverlappingBookingAsync(
        int roomId, DateOnly checkIn, DateOnly checkOut, CancellationToken ct = default)
    {
        return await _context.Bookings
            .AnyAsync(b =>
                b.RoomId == roomId &&
                b.Status == BookingStatus.Confirmed &&
                b.CheckInDate < checkOut &&
                b.CheckOutDate > checkIn, ct);
    }

    public override async Task<IReadOnlyList<Booking>> GetAllAsync(
    CancellationToken ct = default)
    {
        return await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Hotel)
            .Include(b => b.Room)
            .ToListAsync(ct);
    }
}