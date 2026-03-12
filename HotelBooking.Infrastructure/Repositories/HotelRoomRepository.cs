using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Repositories;

public class HotelRoomRepository : BaseRepository<HotelRoom>, IHotelRoomRepository
{
    public HotelRoomRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<HotelRoom>> GetByHotelAsync(
        int hotelId, CancellationToken ct = default)
    {
        return await _context.HotelRooms
            .Where(r => r.HotelId == hotelId)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<HotelRoom>> GetAvailableRoomsAsync(
        int hotelId, DateOnly checkIn, DateOnly checkOut, CancellationToken ct = default)
    {
        // A room is available if it has NO confirmed booking
        // that overlaps with the requested dates
        return await _context.HotelRooms
            .Where(r => r.HotelId == hotelId)
            .Where(r => !r.Bookings.Any(b =>
                b.Status == BookingStatus.Confirmed &&
                b.CheckInDate < checkOut &&
                b.CheckOutDate > checkIn))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<HotelRoom>> GetByFilterAsync(
        int hotelId, RoomType? roomType, int? minCapacity,
        decimal? maxPrice, CancellationToken ct = default)
    {
        var query = _context.HotelRooms
            .Where(r => r.HotelId == hotelId);

        if (roomType.HasValue)
            query = query.Where(r => r.RoomType == roomType.Value);

        if (minCapacity.HasValue)
            query = query.Where(r => r.Capacity >= minCapacity.Value);

        if (maxPrice.HasValue)
            query = query.Where(r => r.PricePerNight <= maxPrice.Value);

        return await query.ToListAsync(ct);
    }
}