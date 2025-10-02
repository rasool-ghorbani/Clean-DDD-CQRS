using Application.Features.Customers.Addresses.Dtos;
using AutoMapper;
using Domain.Aggregates.Customer;

namespace Application.Mappings
{
    public class AddressProfile : Profile
    {
        public AddressProfile()
        {
            CreateMap<Address, AddressDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Street.Value))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City.Value))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Country.Value))
                .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.PostalCode));
        }
    }
}