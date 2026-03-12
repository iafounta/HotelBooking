using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Repositories;

public class HotelRepository : BaseRepository<Hotel>, IHotelRepository
{
    public HotelRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Hotel>> GetByCityAsync(string city, CancellationToken ct = default)
    {
        return await _context.Hotels
            .Where(h => h.City == city)
            .ToListAsync(ct);
    }

    public async Task<Hotel?> GetWithRoomsAsync(int hotelId, CancellationToken ct = default)
    {
        return await _context.Hotels
            .Include(h => h.Rooms)
            .FirstOrDefaultAsync(h => h.Id == hotelId, ct);
    }
}