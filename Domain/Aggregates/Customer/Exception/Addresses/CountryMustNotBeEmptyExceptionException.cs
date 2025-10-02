namespace Domain.Aggregates.Customer.Exception
{
    public class CountryMustNotBeEmptyExceptionException : ArgumentException
    {
        public CountryMustNotBeEmptyExceptionException() : base("Country must not be empty.")
        {
        }
    }
}
