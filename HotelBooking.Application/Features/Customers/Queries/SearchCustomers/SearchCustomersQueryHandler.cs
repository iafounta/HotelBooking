using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using MediatR;

namespace HotelBooking.Application.Features.Customers.Queries.SearchCustomers;

internal sealed class SearchCustomersQueryHandler : IRequestHandler<SearchCustomersQuery, IReadOnlyList<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;

    public SearchCustomersQueryHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<IReadOnlyList<CustomerDto>> Handle(SearchCustomersQuery request, CancellationToken cancellationToken)
    {
        var customers = await _customerRepository.SearchAsync(request.Term, cancellationToken);

        var result = new List<CustomerDto>();

        foreach (var customer in customers)
        {
            var dto = new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                Phone = customer.Phone
            };

            result.Add(dto);
        }

        return result;
    }
}