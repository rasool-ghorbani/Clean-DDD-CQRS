using MediatR;

namespace Application.Features.Customers.Addresses.Commands.CreateAddress
{
    public sealed record CreateAddressCommand(
    Guid CustomerId,
    string Street,
    string City,
    string PostalCode,
    string Country
) : IRequest<Guid>;
}
