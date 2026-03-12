using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.HotelRooms.Queries.GetRoomsByHotel;

public class GetRoomsByHotelQuery : IQuery<IReadOnlyList<HotelRoomDto>>
{
    public int HotelId { get; set; }
}