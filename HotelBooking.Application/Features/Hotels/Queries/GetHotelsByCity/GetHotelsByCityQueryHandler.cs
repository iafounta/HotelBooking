using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.Hotels.Queries.GetHotelsByCity;

internal sealed class GetHotelsByCityQueryHandler : IRequestHandler<GetHotelsByCityQuery, IReadOnlyList<HotelDto>>
{
    private readonly IHotelRepository _hotelRepository;

    public GetHotelsByCityQueryHandler(IHotelRepository hotelRepository)
    {
        _hotelRepository = hotelRepository;
    }

    public async Task<IReadOnlyList<HotelDto>> Handle(GetHotelsByCityQuery request, CancellationToken cancellationToken)
    {
        var hotels = await _hotelRepository.GetByCityAsync(request.City, cancellationToken);

        var result = new List<HotelDto>();

        foreach (var hotel in hotels)
        {
            var dto = new HotelDto
            {
                Id = hotel.Id,
                Name = hotel.Name,
                City = hotel.City,
                Country = hotel.Country,
                StarRating = hotel.StarRating
            };

            result.Add(dto);
        }

        return result;
    }
}