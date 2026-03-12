using System;
using System.Collections.Generic;
using System.Text;

namespace HotelBooking.Domain.Entities
{
    public class HotelRoomNotFoundException : Abstractions.AbstractDomainException
    {
        public HotelRoomNotFoundException(int id)
            : base($"Hotel room with ID {id} was not found.") { }
    }
}
