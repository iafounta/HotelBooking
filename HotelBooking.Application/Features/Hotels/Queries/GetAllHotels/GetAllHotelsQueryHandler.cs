using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.Hotels.Queries.GetAllHotels;

internal sealed class GetAllHotelsQueryHandler : IRequestHandler<GetAllHotelsQuery, IReadOnlyList<HotelDto>>
{
    private readonly IHotelRepository _hotelRepository;

    public GetAllHotelsQueryHandler(IHotelRepository hotelRepository)
    {
        _hotelRepository = hotelRepository;
    }

    public async Task<IReadOnlyList<HotelDto>> Handle(GetAllHotelsQuery request, CancellationToken cancellationToken)
    {
        var hotels = await _hotelRepository.GetAllAsync(cancellationToken);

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