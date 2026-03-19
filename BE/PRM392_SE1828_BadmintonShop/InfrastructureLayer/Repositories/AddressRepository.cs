using DomainLayer.Entities;
using DomainLayer.InterfaceRepository;
using InfrastructureLayer.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repositories
{
    public class AddressRepository : GenericRepository<Address>, IAddressRepository
    {
        public AddressRepository(BadmintonDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Address>> GetByUserIdAsync(Guid userId)
        {
            return await _dbSet
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault)
                .ThenByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<Address?> GetDefaultAddressByUserIdAsync(Guid userId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(a => a.UserId == userId && a.IsDefault);
        }

        public async Task SetDefaultAddressAsync(Guid userId, Guid addressId)
        {
            // B? default c?a t?t c? các ??a ch? khác
            var addresses = await _dbSet.Where(a => a.UserId == userId).ToListAsync();
            foreach (var addr in addresses)
            {
                addr.IsDefault = addr.Id == addressId;
            }
        }
    }
}
