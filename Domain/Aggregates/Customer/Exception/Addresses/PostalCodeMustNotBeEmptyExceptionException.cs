namespace Domain.Aggregates.Customer.Exception.Addresses
{
    public class PostalCodeMustNotBeEmptyExceptionException : ArgumentException
    {
        public PostalCodeMustNotBeEmptyExceptionException() : base("PostalCode must not be empty.")
        {
        }
    }
}
