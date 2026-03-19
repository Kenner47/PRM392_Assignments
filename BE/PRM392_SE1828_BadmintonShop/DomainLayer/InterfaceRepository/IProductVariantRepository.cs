using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.InterfaceRepository
{
    public interface IProductVariantRepository : IGenericRepository<ProductVariant>
    {
        Task<ProductVariant?> GetBySkuAsync(string sku);
        Task<IEnumerable<ProductVariant>> GetByProductIdAsync(Guid productId);
        Task<ProductVariant?> GetByIdWithProductAsync(Guid id);
    }
}
