using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.HotelRooms.Commands.DeleteHotelRoom;

internal sealed class DeleteHotelRoomCommandHandler : IRequestHandler<DeleteHotelRoomCommand>
{
    private readonly IHotelRoomRepository _roomRepository;

    public DeleteHotelRoomCommandHandler(IHotelRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task Handle(DeleteHotelRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await _roomRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new HotelRoomNotFoundException(request.Id);

        await _roomRepository.DeleteAsync(room, cancellationToken);
    }
}