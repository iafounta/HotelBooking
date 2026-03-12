namespace HotelBooking.Domain.Entities;

public class CustomerNotFoundException : Abstractions.AbstractDomainException
{
    public CustomerNotFoundException(int id)
        : base($"Customer with ID {id} was not found.") { }
}