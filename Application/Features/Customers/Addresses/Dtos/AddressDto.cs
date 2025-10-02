namespace Application.Features.Customers.Addresses.Dtos
{
    public sealed record AddressDto(
    Guid Id,
    string Street,
    string City,
    string PostalCode,
    string Country,
    bool IsDeleted
);

}
