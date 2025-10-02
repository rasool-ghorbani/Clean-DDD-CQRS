using MediatR;

namespace Application.Features.Customers.Addresses.Commands.UpdateAddress
{
    public sealed record UpdateAddressCommand(
    Guid AddressId,
    string Street,
    string City,
    string PostalCode,
    string Country
) : IRequest;
}
