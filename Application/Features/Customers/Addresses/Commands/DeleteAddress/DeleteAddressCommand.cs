using MediatR;

namespace Application.Features.Customers.Addresses.Commands.DeleteAddress
{
    public sealed record DeleteAddressCommand(Guid AddressId) : IRequest;
}
