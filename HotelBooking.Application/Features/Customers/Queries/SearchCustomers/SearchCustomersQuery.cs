using HotelBooking.Application.Abstractions;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Features.Customers.Queries.SearchCustomers;

public class SearchCustomersQuery : IQuery<IReadOnlyList<CustomerDto>>
{
    public string Term { get; set; } = string.Empty;
}