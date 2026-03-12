using HotelBooking.Domain.Abstractions;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Domain.Entities;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> GetCustomersWithBookingsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> SearchAsync(string term, CancellationToken cancellationToken = default);

}