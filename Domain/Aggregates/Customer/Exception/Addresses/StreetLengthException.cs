namespace Domain.Aggregates.Customer.Exception.Addresses
{
    public class StreetLengthException : ArgumentException
    {
        public StreetLengthException() : base("Street must be less than 100 characters.")
        {
        }
    }
}
