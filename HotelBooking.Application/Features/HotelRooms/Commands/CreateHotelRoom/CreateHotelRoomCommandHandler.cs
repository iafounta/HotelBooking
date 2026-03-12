using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.HotelRooms.Commands.CreateHotelRoom;

internal sealed class CreateHotelRoomCommandHandler : IRequestHandler<CreateHotelRoomCommand, HotelRoomDto>
{
    private readonly IHotelRoomRepository _roomRepository;
    private readonly IHotelRepository _hotelRepository;

    public CreateHotelRoomCommandHandler(
        IHotelRoomRepository roomRepository,
        IHotelRepository hotelRepository)
    {
        _roomRepository = roomRepository;
        _hotelRepository = hotelRepository;
    }

    public async Task<HotelRoomDto> Handle(CreateHotelRoomCommand request, CancellationToken cancellationToken)
    {
        var hotel = await _hotelRepository.GetByIdAsync(request.HotelId, cancellationToken)
            ?? throw new HotelNotFoundException(request.HotelId);

        var room = new HotelRoom
        {
            HotelId = request.HotelId,
            RoomNumber = request.RoomNumber,
            RoomType = request.RoomType,
            Capacity = request.Capacity,
            PricePerNight = request.PricePerNight,
            IsAvailable = true
        };

        await _roomRepository.AddAsync(room, cancellationToken);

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

        return dto;
    }
}