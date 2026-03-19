using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.InterfaceRepository
{
    public interface ICartItemRepository : IGenericRepository<CartItem>
    {
        Task<CartItem?> GetByCartAndVariantAsync(Guid cartId, Guid productVariantId);
        Task<IEnumerable<CartItem>> GetByCartIdAsync(Guid cartId);
    }
}
