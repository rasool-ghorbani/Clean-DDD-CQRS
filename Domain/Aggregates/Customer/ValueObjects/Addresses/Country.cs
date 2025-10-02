using Domain.Aggregates.Customer.Exception;
using Domain.Aggregates.Customer.Exception.Addresses;
using Domain.SeedWork;

namespace Domain.Aggregates.Customer.ValueObjects.Addresses
{
    public sealed class Country : ValueObject
    {
        public string Value { get; }

        private Country(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new CountryMustNotBeEmptyExceptionException();

            if (value.Length > 50)
                throw new CountryLengthException();

            Value = value.Trim();
        }

        public static Country Create(string value) => new Country(value);

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }

}
