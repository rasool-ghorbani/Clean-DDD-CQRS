namespace Domain.Aggregates.Customer.Exception.Addresses
{
    public class CityLengthException : ArgumentException
    {
        public CityLengthException() : base("City must be less than 50 characters.")
        {
        }
    }
}
