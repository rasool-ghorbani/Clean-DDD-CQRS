using Application.Exceptions;
using Application.Features.Customers.Addresses.Dtos;
using AutoMapper;
using Domain.Aggregates.Customer.Repositories;
using MediatR;

namespace Application.Features.Customers.Addresses.Queries.GetAddressById
{
    public sealed class GetAddressByIdQueryHandler : IRequestHandler<GetAddressByIdQuery, AddressDto?>
    {
        private readonly IAddressRepository _addressRepository;
        private readonly IMapper _mapper;

        public GetAddressByIdQueryHandler(IAddressRepository addressRepository, IMapper mapper)
        {
            _addressRepository = addressRepository;
            _mapper = mapper;
        }

        public async Task<AddressDto?> Handle(GetAddressByIdQuery request, CancellationToken cancellationToken)
        {
            var address = await _addressRepository.GetByIdAsync(request.AddressId, cancellationToken);

            if (address is null)
                throw new NotFoundException(nameof(address), request.AddressId);

            return _mapper.Map<AddressDto>(address);
        }
    }
}
