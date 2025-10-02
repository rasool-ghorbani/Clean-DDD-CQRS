using Domain.Aggregates.Customer;
using Domain.Aggregates.Customer.Repositories;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories
{
    public sealed class AddressRepository : IAddressRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public AddressRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Guid> AddAsync(Address address, CancellationToken cancellationToken = default)
        {
            await _dbContext.Addresses.AddAsync(address, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return address.Id;
        }

        public async Task<Address?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Addresses
                .Where(a => !a.IsDeleted)
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<List<Address>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Addresses
                .AsNoTracking()
                .Where(a => a.CustomerId == customerId && !a.IsDeleted)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Address>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Addresses
                .AsNoTracking()
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Where(a => !a.IsDeleted)
                .ToListAsync(cancellationToken);
        }

        public async Task UpdateAsync(Address address, CancellationToken cancellationToken = default)
        {
            _dbContext.Addresses.Update(address);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var address = await _dbContext.Addresses.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

            if (address is null)
                return;

            address.Delete(); // Soft Delete → IsDeleted = true
            _dbContext.Addresses.Update(address);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
