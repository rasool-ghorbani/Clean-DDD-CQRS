using Domain.Aggregates.Customer.ValueObjects.Addresses;
using Domain.SeedWork;

namespace Domain.Aggregates.Customer
{
    public sealed class Address : Entity<Guid>
    {
        public Guid CustomerId { get; private set; }
        public Street Street { get; private set; }
        public City City { get; private set; }
        public PostalCode PostalCode { get; private set; }
        public Country Country { get; private set; }
        public bool IsDeleted { get; private set; }

        private Address() { } // For EF Core

        public Address(Guid customerId, Street street, City city, PostalCode postalCode, Country country)
        {
            Id = Guid.NewGuid();
            CustomerId = customerId;
            Street = street;
            City = city;
            PostalCode = postalCode;
            Country = country;
            IsDeleted = false;
        }

        public void Update(Street street, City city, PostalCode postalCode, Country country)
        {
            Street = street;
            City = city;
            PostalCode = postalCode;
            Country = country;
        }

        public void Delete() => IsDeleted = true;

        public void Restore() => IsDeleted = false;

        public Customer Customer { get; private set; }
    }
}
