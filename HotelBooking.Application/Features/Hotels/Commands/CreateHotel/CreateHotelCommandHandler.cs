using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.Hotels.Commands.CreateHotel;

internal sealed class CreateHotelCommandHandler : IRequestHandler<CreateHotelCommand, HotelDto>
{
    private readonly IHotelRepository _hotelRepository;

    public CreateHotelCommandHandler(IHotelRepository hotelRepository)
    {
        _hotelRepository = hotelRepository;
    }

    public async Task<HotelDto> Handle(CreateHotelCommand request, CancellationToken cancellationToken)
    {
        var hotel = new Hotel
        {
            Name = request.Name,
            Address = request.Address,
            City = request.City,
            Country = request.Country,
            StarRating = request.StarRating,
            Phone = request.Phone,
            Email = request.Email
        };

        await _hotelRepository.AddAsync(hotel, cancellationToken);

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