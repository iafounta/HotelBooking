using HotelBooking.Application.Abstractions;

namespace HotelBooking.Application.Features.HotelRooms.Commands.DeleteHotelRoom;

public class DeleteHotelRoomCommand : ICommand
{
    public int Id { get; set; }
}