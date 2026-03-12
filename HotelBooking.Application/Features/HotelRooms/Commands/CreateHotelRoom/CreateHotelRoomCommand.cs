using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.Features.HotelRooms.Commands.CreateHotelRoom;

public class CreateHotelRoomCommand : ICommand<HotelRoomDto>
{
    public int HotelId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public RoomType RoomType { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
}