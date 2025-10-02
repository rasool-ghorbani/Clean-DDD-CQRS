using Domain.Aggregates.Customer.Exception;
using Domain.Aggregates.Customer.Exception.Addresses;
using Domain.SeedWork;

namespace Domain.Aggregates.Customer.ValueObjects.Addresses
{
    public sealed class City : ValueObject
    {
        public string Value { get; }

        private City(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new CityMustNotBeEmptyExceptionException();

            if (value.Length > 50)
                throw new CityLengthException();

            Value = value.Trim();
        }

        public static City Create(string value) => new City(value);

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }

}
