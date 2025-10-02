using Application.Exceptions;
using Domain.Aggregates.Customer.Repositories;
using Domain.Aggregates.Customer.ValueObjects.Addresses;
using MediatR;

namespace Application.Features.Customers.Addresses.Commands.UpdateAddress
{
    public sealed class UpdateAddressCommandHandler : IRequestHandler<UpdateAddressCommand>
    {
        private readonly ICustomerRepository _customerRepository;

        private readonly IAddressRepository _addressRepository;

        public UpdateAddressCommandHandler(IAddressRepository addressRepository, ICustomerRepository customerRepository)
        {
            _addressRepository = addressRepository;
            _customerRepository = customerRepository;
        }

        public async Task Handle(UpdateAddressCommand request, CancellationToken cancellationToken)
        {
            var address = await _addressRepository.GetByIdAsync(request.AddressId, cancellationToken);

            if (address is null)
                throw new NotFoundException(nameof(address), request.AddressId);

            var customer = await _customerRepository.GetByIdAsync(address.CustomerId, cancellationToken);

            if (customer is null)
                throw new NotFoundException(nameof(customer), address.CustomerId);

            customer.UpdateAddress(
                address.Id,
                Street.Create(request.Street),
                City.Create(request.City),
                PostalCode.Create(request.PostalCode),
                Country.Create(request.Country)
            );

            await _addressRepository.UpdateAsync(address, cancellationToken);
        }
    }
}