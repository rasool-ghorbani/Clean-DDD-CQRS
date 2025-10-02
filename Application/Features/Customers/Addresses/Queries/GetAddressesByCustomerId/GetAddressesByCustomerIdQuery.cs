using Application.Features.Customers.Addresses.Dtos;
using MediatR;

namespace Application.Features.Customers.Addresses.Queries.GetAddressesByCustomerId
{
    public sealed record GetAddressesByCustomerIdQuery(Guid CustomerId) : IRequest<List<AddressDto>>;
}
