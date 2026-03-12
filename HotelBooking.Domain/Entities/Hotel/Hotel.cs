namespace HotelBooking.Domain.Entities;

public class Hotel : Abstractions.AbstractEntity
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int StarRating { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public ICollection<HotelRoom> Rooms { get; set; } = new List<HotelRoom>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}