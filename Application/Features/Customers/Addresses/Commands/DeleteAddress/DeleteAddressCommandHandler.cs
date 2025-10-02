using Application.Exceptions;
using Domain.Aggregates.Customer.Repositories;
using MediatR;

namespace Application.Features.Customers.Addresses.Commands.DeleteAddress
{
    public sealed class DeleteAddressCommandHandler : IRequestHandler<DeleteAddressCommand>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IAddressRepository _addressRepository;

        public DeleteAddressCommandHandler(ICustomerRepository customerRepository, IAddressRepository addressRepository)
        {
            _customerRepository = customerRepository;
            _addressRepository = addressRepository;
        }

        public async Task Handle(DeleteAddressCommand request, CancellationToken cancellationToken)
        {
            var address = await _addressRepository.GetByIdAsync(request.AddressId, cancellationToken);

            if (address is null)
                throw new NotFoundException(nameof(address), request.AddressId);

            var customer = await _customerRepository.GetByIdAsync(address.CustomerId, cancellationToken);

            if (customer is null)
                throw new NotFoundException(nameof(customer), address.CustomerId);

            customer.RemoveAddress(address);

            await _addressRepository.DeleteAsync(address.Id, cancellationToken);
        }
    }
}