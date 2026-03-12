using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.Customers.Queries.GetAllCustomers;

public class GetAllCustomersQuery : IQuery<IReadOnlyList<CustomerDto>>
{
}