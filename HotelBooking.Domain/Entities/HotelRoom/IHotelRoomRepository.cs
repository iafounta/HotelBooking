using HotelBooking.Domain.Abstractions;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Domain.Entities;

public interface IHotelRoomRepository : IRepository<HotelRoom>
{
    Task<IReadOnlyList<HotelRoom>> GetByHotelAsync(int hotelId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<HotelRoom>> GetAvailableRoomsAsync(int hotelId, DateOnly checkIn, DateOnly checkOut, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HotelRoom>> GetByFilterAsync(int hotelId, RoomType? roomType, int? minCapacity, decimal? maxPrice, CancellationToken cancellationToken = default);
}