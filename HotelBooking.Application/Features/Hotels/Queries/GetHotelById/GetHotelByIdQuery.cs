using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.Hotels.Queries.GetHotelById;

public class GetHotelByIdQuery : IQuery<HotelDto>
{
    public int HotelId { get; set; }
}