using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.Hotels.Commands.DeleteHotel;

internal sealed class DeleteHotelCommandHandler : IRequestHandler<DeleteHotelCommand>
{
    private readonly IHotelRepository _hotelRepository;

    public DeleteHotelCommandHandler(IHotelRepository hotelRepository)
    {
        _hotelRepository = hotelRepository;
    }

    public async Task Handle(DeleteHotelCommand request, CancellationToken cancellationToken)
    {
        var hotel = await _hotelRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new HotelNotFoundException(request.Id);

        await _hotelRepository.DeleteAsync(hotel, cancellationToken);
    }
}