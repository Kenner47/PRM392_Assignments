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
    public class CartItemRepository : GenericRepository<CartItem>, ICartItemRepository
    {
        public CartItemRepository(BadmintonDbContext context) : base(context)
        {
        }

        public async Task<CartItem?> GetByCartAndVariantAsync(Guid cartId, Guid productVariantId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductVariantId == productVariantId);
        }

        public async Task<IEnumerable<CartItem>> GetByCartIdAsync(Guid cartId)
        {
            return await _dbSet
                .Include(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .Where(ci => ci.CartId == cartId)
                .ToListAsync();
        }
    }
}
