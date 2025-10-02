using Domain.Aggregates.Customer.Exception.Addresses;
using Domain.SeedWork;

namespace Domain.Aggregates.Customer.ValueObjects.Addresses
{
    public sealed class Street : ValueObject
    {
        public string Value { get; }

        private Street(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new StreetLengthException();

            if (value.Length > 100)
                throw new StreetLengthException();

            Value = value.Trim();
        }

        public static Street Create(string value) => new Street(value);

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }

}
