using MediatR;

namespace HotelBooking.Application.Abstractions;

public interface IQuery<TResponse> : IRequest<TResponse> { }