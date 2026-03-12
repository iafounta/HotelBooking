namespace HotelBooking.Domain.Entities;

public class HotelNotFoundException : Abstractions.AbstractDomainException
{
    public HotelNotFoundException(int id)
        : base($"Hotel with ID {id} was not found.") { }
}