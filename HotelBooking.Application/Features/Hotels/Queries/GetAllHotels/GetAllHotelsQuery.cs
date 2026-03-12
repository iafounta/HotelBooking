using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.Hotels.Queries.GetAllHotels;

public class GetAllHotelsQuery : IQuery<IReadOnlyList<HotelDto>>
{
}