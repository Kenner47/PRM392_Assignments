using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.InterfaceRepository
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product?> GetBySlugAsync(string slug);
        Task<Product?> GetByIdWithDetailsAsync(Guid id);
        Task<IEnumerable<Product>> GetByCategoryIdAsync(Guid categoryId);
        Task<IEnumerable<Product>> GetByBrandIdAsync(Guid brandId);
        Task<(IEnumerable<Product> Products, int TotalCount)> SearchProductsAsync(
            string? keyword,
            Guid? categoryId,
            Guid? brandId,
            decimal? minPrice,
            decimal? maxPrice,
            int page,
            int pageSize);
    }
}
