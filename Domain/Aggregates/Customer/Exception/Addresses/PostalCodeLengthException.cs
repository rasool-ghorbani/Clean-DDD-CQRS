namespace Domain.Aggregates.Customer.Exception.Addresses
{
    public class PostalCodeLengthException : ArgumentException
    {
        public PostalCodeLengthException() : base("PostalCode must be less than 20 characters.")
        {
        }
    }
}
