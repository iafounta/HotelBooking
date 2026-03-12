namespace HotelBooking.Domain.Entities;

public class RoomNotAvailableException : Abstractions.AbstractDomainException
{
    public RoomNotAvailableException(int roomId, DateOnly checkIn, DateOnly checkOut)
        : base($"Room {roomId} is not available from {checkIn} to {checkOut}.") { }
}