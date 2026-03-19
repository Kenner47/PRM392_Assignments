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
    public class StockImportDetailRepository : GenericRepository<StockImportDetail>, IStockImportDetailRepository
    {
        public StockImportDetailRepository(BadmintonDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<StockImportDetail>> GetByStockImportIdAsync(Guid stockImportId)
        {
            return await _dbSet
                .Where(d => d.StockImportId == stockImportId)
                .OrderBy(d => d.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockImportDetail>> GetByStockImportIdWithProductAsync(Guid stockImportId)
        {
            return await _dbSet
                .Include(d => d.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .Where(d => d.StockImportId == stockImportId)
                .OrderBy(d => d.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockImportDetail>> GetByProductVariantIdAsync(Guid productVariantId)
        {
            return await _dbSet
                .Include(d => d.StockImport)
                    .ThenInclude(si => si.Supplier)
                .Where(d => d.ProductVariantId == productVariantId)
                .OrderByDescending(d => d.StockImport.ImportDate)
                .ToListAsync();
        }

        public async Task<StockImportDetail?> GetByIdWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(d => d.StockImport)
                    .ThenInclude(si => si.Supplier)
                .Include(d => d.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .FirstOrDefaultAsync(d => d.Id == id);
        }
    }
}
