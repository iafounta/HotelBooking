using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.Features.HotelRooms.Commands.UpdateHotelRoom;

public class UpdateHotelRoomCommand : ICommand<HotelRoomDto>
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public RoomType RoomType { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
}