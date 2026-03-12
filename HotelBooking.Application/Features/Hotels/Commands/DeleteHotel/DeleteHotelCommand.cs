using HotelBooking.Application.Abstractions;

namespace HotelBooking.Application.Features.Hotels.Commands.DeleteHotel;

public class DeleteHotelCommand : ICommand
{
    public int Id { get; set; }
}