using Domain.Aggregates.Customer.Exception.Addresses;
using Domain.SeedWork;

namespace Domain.Aggregates.Customer.ValueObjects.Addresses
{
    public sealed class PostalCode : ValueObject
    {
        public string Value { get; }

        private PostalCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new PostalCodeMustNotBeEmptyExceptionException();

            if (value.Length > 20)
                throw new PostalCodeLengthException();

            Value = value.Trim();
        }

        public static PostalCode Create(string value) => new PostalCode(value);

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }

}
