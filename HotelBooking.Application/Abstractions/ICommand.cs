using MediatR;

namespace HotelBooking.Application.Abstractions;

public interface ICommand : IRequest { }

public interface ICommand<TResponse> : IRequest<TResponse> { }