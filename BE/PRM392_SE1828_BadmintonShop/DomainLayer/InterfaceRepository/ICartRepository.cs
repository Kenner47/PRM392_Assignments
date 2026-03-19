using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.InterfaceRepository
{
    public interface ICartRepository : IGenericRepository<Cart>
    {
        Task<Cart?> GetByUserIdWithItemsAsync(Guid userId);
        Task<Cart?> GetCartWithItemsAndProductsAsync(Guid userId);
    }
}
