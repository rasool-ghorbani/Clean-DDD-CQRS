namespace Domain.Aggregates.Customer.Exception
{
    public class CityMustNotBeEmptyExceptionException : ArgumentException
    {
        public CityMustNotBeEmptyExceptionException() : base("City must not be empty.")
        {
        }
    }
}
