namespace Domain.Aggregates.Customer.Exception.Addresses
{
    public class AddressNotFoundException : ArgumentException
    {
        public AddressNotFoundException() : base("Address not found.")
        {
        }
    }
}
