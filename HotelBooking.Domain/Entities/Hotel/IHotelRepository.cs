using HotelBooking.Domain.Abstractions;

namespace HotelBooking.Domain.Entities;

public interface IHotelRepository : IRepository<Hotel>
{
    Task<IReadOnlyList<Hotel>> GetByCityAsync(string city, CancellationToken cancellationToken = default);
    Task<Hotel?> GetWithRoomsAsync(int hotelId, CancellationToken cancellationToken = default);
}