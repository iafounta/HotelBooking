using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.Customers.Queries.GetCustomerById;

public class GetCustomerByIdQuery : IQuery<CustomerDto>
{
    public int CustomerId { get; set; }
}