using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace DomainLayer.InterfaceRepository
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order?> GetByOrderNumberAsync(string orderNumber);
        Task<Order?> GetByIdWithDetailsAsync(Guid id);
        Task<IEnumerable<Order>> GetByUserIdAsync(Guid userId);
        Task<(IEnumerable<Order> Orders, int TotalCount)> GetPagedByUserIdAsync(Guid userId, int page, int pageSize);
        Task<(IEnumerable<Order> Orders, int TotalCount)> GetPagedByStatusAsync(OrderStatus status, int page, int pageSize);
        Task<string> GenerateOrderNumberAsync();
    }
}
