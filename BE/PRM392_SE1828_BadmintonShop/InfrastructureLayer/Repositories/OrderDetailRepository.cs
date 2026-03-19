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
    public class OrderDetailRepository : GenericRepository<OrderDetail>, IOrderDetailRepository
    {
        public OrderDetailRepository(BadmintonDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<OrderDetail>> GetByOrderIdAsync(Guid orderId)
        {
            return await _dbSet
                .Include(od => od.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                        .ThenInclude(p => p.ProductImages)
                .Where(od => od.OrderId == orderId)
                .ToListAsync();
        }
    }
}
