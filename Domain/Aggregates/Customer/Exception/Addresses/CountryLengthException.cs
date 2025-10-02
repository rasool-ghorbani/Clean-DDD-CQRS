namespace Domain.Aggregates.Customer.Exception.Addresses
{
    public class CountryLengthException : ArgumentException
    {
        public CountryLengthException() : base("Country must be less than 50 characters.")
        {
        }
    }
}
