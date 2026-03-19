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
    public class ProductVariantRepository : GenericRepository<ProductVariant>, IProductVariantRepository
    {
        public ProductVariantRepository(BadmintonDbContext context) : base(context)
        {
        }

        public async Task<ProductVariant?> GetBySkuAsync(string sku)
        {
            return await _dbSet
                .Include(pv => pv.Product)
                .FirstOrDefaultAsync(pv => pv.Sku == sku);
        }

        public async Task<IEnumerable<ProductVariant>> GetByProductIdAsync(Guid productId)
        {
            return await _dbSet
                .Where(pv => pv.ProductId == productId && pv.IsActive)
                .OrderBy(pv => pv.Size)
                .ToListAsync();
        }

        public async Task<ProductVariant?> GetByIdWithProductAsync(Guid id)
        {
            return await _dbSet
                .Include(pv => pv.Product)
                    .ThenInclude(p => p.Brand)
                .Include(pv => pv.Product)
                    .ThenInclude(p => p.Category)
                .Include(pv => pv.Product)
                    .ThenInclude(p => p.ProductImages)
                .FirstOrDefaultAsync(pv => pv.Id == id);
        }
    }
}
