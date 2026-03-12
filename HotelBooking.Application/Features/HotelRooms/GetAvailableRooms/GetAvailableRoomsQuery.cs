using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.HotelRooms.Queries.GetAvailableRooms;

public class GetAvailableRoomsQuery : IQuery<IReadOnlyList<HotelRoomDto>>
{
    public int HotelId { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
}