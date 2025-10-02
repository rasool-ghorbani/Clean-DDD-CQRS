namespace Domain.Aggregates.Customer.Exception
{
    public class StreetMustNotBeEmptyExceptionException : ArgumentException
    {
        public StreetMustNotBeEmptyExceptionException() : base("Street must not be empty.")
        {
        }
    }
}
