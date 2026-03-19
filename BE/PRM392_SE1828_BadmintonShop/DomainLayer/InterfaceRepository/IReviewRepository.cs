using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.InterfaceRepository
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task<IEnumerable<Review>> GetByProductIdAsync(Guid productId);
        Task<IEnumerable<Review>> GetByUserIdAsync(Guid userId);
        Task<double> GetAverageRatingAsync(Guid productId);
        Task<(IEnumerable<Review> Reviews, int TotalCount)> GetPagedByProductIdAsync(Guid productId, int page, int pageSize);
    }
}
