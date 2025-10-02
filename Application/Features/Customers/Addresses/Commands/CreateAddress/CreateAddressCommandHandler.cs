using Application.Exceptions;
using Domain.Aggregates.Customer;
using Domain.Aggregates.Customer.Repositories;
using Domain.Aggregates.Customer.ValueObjects.Addresses;
using MediatR;

namespace Application.Features.Customers.Addresses.Commands.CreateAddress
{
    public sealed class CreateAddressCommandHandler : IRequestHandler<CreateAddressCommand, Guid>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IAddressRepository _addressRepository;

        public CreateAddressCommandHandler(ICustomerRepository customerRepository, IAddressRepository addressRepository)
        {
            _customerRepository = customerRepository;
            _addressRepository = addressRepository;
        }

        public async Task<Guid> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);

            if (customer is null)
                throw new NotFoundException(nameof(customer), request.CustomerId);

            var address = customer.AddAddress(
                new Domain.Aggregates.Customer.Address(
                    customer.Id,
                    Street.Create(request.Street),
                    City.Create(request.City),
                    PostalCode.Create(request.PostalCode),
                    Country.Create(request.Country))
            );

            await _addressRepository.AddAsync(address,cancellationToken);

            return address.Id;
        }
    }
}
