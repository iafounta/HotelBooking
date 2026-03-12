using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.Hotels.Commands.UpdateHotel;

internal sealed class UpdateHotelCommandHandler : IRequestHandler<UpdateHotelCommand, HotelDto>
{
    private readonly IHotelRepository _hotelRepository;

    public UpdateHotelCommandHandler(IHotelRepository hotelRepository)
    {
        _hotelRepository = hotelRepository;
    }

    public async Task<HotelDto> Handle(UpdateHotelCommand request, CancellationToken cancellationToken)
    {
        var hotel = await _hotelRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new HotelNotFoundException(request.Id);

        hotel.Name = request.Name;
        hotel.Address = request.Address;
        hotel.City = request.City;
        hotel.Country = request.Country;
        hotel.StarRating = request.StarRating;
        hotel.Phone = request.Phone;
        hotel.Email = request.Email;

        await _hotelRepository.UpdateAsync(hotel, cancellationToken);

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