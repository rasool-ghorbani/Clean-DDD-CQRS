using Application.Features.Customers.Addresses.Dtos;
using MediatR;

namespace Application.Features.Customers.Addresses.Queries.GetAddressById
{
    public sealed record GetAddressByIdQuery(Guid AddressId) : IRequest<AddressDto?>;
}
