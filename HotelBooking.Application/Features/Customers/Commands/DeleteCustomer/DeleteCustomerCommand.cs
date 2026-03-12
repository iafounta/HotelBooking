using HotelBooking.Application.Abstractions;

namespace HotelBooking.Application.Features.Customers.Commands.DeleteCustomer;

public class DeleteCustomerCommand : ICommand
{
    public int Id { get; set; }
}