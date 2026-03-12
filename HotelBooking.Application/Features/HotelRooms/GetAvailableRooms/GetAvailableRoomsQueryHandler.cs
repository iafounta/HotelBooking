using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.HotelRooms.Queries.GetAvailableRooms;

internal sealed class GetAvailableRoomsQueryHandler : IRequestHandler<GetAvailableRoomsQuery, IReadOnlyList<HotelRoomDto>>
{
    private readonly IHotelRoomRepository _roomRepository;
    private readonly IHotelRepository _hotelRepository;

    public GetAvailableRoomsQueryHandler(
        IHotelRoomRepository roomRepository,
        IHotelRepository hotelRepository)
    {
        _roomRepository = roomRepository;
        _hotelRepository = hotelRepository;
    }

    public async Task<IReadOnlyList<HotelRoomDto>> Handle(GetAvailableRoomsQuery request, CancellationToken cancellationToken)
    {
        var hotel = await _hotelRepository.GetByIdAsync(request.HotelId, cancellationToken)
            ?? throw new HotelNotFoundException(request.HotelId);

        var rooms = await _roomRepository.GetAvailableRoomsAsync(
            request.HotelId, request.CheckInDate, request.CheckOutDate, cancellationToken);

        var result = new List<HotelRoomDto>();

        foreach (var room in rooms)
        {
            var dto = new HotelRoomDto
            {
                Id = room.Id,
                HotelId = room.HotelId,
                HotelName = hotel.Name,
                RoomNumber = room.RoomNumber,
                RoomType = room.RoomType,
                Capacity = room.Capacity,
                PricePerNight = room.PricePerNight,
                IsAvailable = room.IsAvailable
            };

            result.Add(dto);
        }

        return result;
    }
}