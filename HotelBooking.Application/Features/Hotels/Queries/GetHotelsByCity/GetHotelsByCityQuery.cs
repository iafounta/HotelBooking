using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.Hotels.Queries.GetHotelsByCity;

public class GetHotelsByCityQuery : IQuery<IReadOnlyList<HotelDto>>
{
    public string City { get; set; } = string.Empty;
}