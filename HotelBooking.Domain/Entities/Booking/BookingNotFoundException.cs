namespace HotelBooking.Domain.Entities;

public class BookingNotFoundException : Abstractions.AbstractDomainException
{
    public BookingNotFoundException(int id)
        : base($"Booking with ID {id} was not found.") { }
}