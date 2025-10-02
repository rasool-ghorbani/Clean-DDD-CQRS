namespace Domain.Aggregates.Customer.Repositories
{
    public interface IAddressRepository
    {
        Task<Guid> AddAsync(Address address, CancellationToken cancellationToken = default);
        Task<Address?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<Address>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
        Task<List<Address>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task UpdateAsync(Address address, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default); // Soft Delete
    }
}
