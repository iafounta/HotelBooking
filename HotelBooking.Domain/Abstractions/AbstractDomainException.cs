namespace HotelBooking.Domain.Abstractions
{
    public abstract class AbstractDomainException : Exception
    {
        protected AbstractDomainException(string message) : base(message) { }
    }
}
