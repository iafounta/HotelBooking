using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Repositories;

public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext context) : base(context) { }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(c => c.Email == email, ct);
    }

    public async Task<IReadOnlyList<Customer>> GetCustomersWithBookingsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .Include(c => c.Bookings)
                .ThenInclude(b => b.Hotel)
            .Include(c => c.Bookings)
                .ThenInclude(b => b.Room)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Customer>> GetWithBookingsAsync(CancellationToken ct = default)
    {
        return await _context.Customers
            .Include(c => c.Bookings)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Customer>> SearchAsync(string term, CancellationToken ct = default)
    {
        return await _context.Customers
            .Where(c => c.FirstName.Contains(term)
                     || c.LastName.Contains(term)
                     || c.Email.Contains(term))
            .ToListAsync(ct);
    }
}