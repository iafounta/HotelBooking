using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.Hotels.Queries.GetHotelById;

internal sealed class GetHotelByIdQueryHandler : IRequestHandler<GetHotelByIdQuery, HotelDto>
{
    private readonly IHotelRepository _hotelRepository;

    public GetHotelByIdQueryHandler(IHotelRepository hotelRepository)
    {
        _hotelRepository = hotelRepository;
    }

    public async Task<HotelDto> Handle(GetHotelByIdQuery request, CancellationToken cancellationToken)
    {
        var hotel = await _hotelRepository.GetByIdAsync(request.HotelId, cancellationToken)
            ?? throw new HotelNotFoundException(request.HotelId);

        var dto = new HotelDto
        {
            Id = hotel.Id,
            Name = hotel.Name,
            City = hotel.City,
            Country = hotel.Country,
            StarRating = hotel.StarRating
        };

        return dto;
    }
}