using Application.Features.Customers.Addresses.Dtos;
using AutoMapper;
using Domain.Aggregates.Customer.Repositories;
using MediatR;

namespace Application.Features.Customers.Addresses.Queries.GetAddressesByCustomerId
{
    public sealed class GetAddressesByCustomerIdQueryHandler : IRequestHandler<GetAddressesByCustomerIdQuery, List<AddressDto>>
    {
        private readonly IAddressRepository _addressRepository;
        private readonly IMapper _mapper;

        public GetAddressesByCustomerIdQueryHandler(IAddressRepository addressRepository, IMapper mapper)
        {
            _addressRepository = addressRepository;
            _mapper = mapper;
        }

        public async Task<List<AddressDto>> Handle(GetAddressesByCustomerIdQuery request, CancellationToken cancellationToken)
        {
            var addresses = await _addressRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);

            return _mapper.Map<List<AddressDto>>(addresses);
        }
    }
}