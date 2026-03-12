using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.HotelRooms.Commands.UpdateHotelRoom;

internal sealed class UpdateHotelRoomCommandHandler
    : IRequestHandler<UpdateHotelRoomCommand, HotelRoomDto>
{
    private readonly IHotelRoomRepository _roomRepository;

    public UpdateHotelRoomCommandHandler(IHotelRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task<HotelRoomDto> Handle(
        UpdateHotelRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await _roomRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new HotelRoomNotFoundException(request.Id);

        room.RoomNumber = request.RoomNumber;
        room.RoomType = request.RoomType;
        room.Capacity = request.Capacity;
        room.PricePerNight = request.PricePerNight;

        await _roomRepository.UpdateAsync(room, cancellationToken);

        return new HotelRoomDto
        {
            Id = room.Id,
            HotelId = room.HotelId,
            RoomNumber = room.RoomNumber,
            RoomType = room.RoomType,
            Capacity = room.Capacity,
            PricePerNight = room.PricePerNight,
            IsAvailable = room.IsAvailable
        };
    }
}