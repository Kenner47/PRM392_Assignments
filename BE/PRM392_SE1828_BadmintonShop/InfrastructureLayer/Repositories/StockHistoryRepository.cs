using DomainLayer.Entities;
using DomainLayer.InterfaceRepository;
using InfrastructureLayer.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace InfrastructureLayer.Repositories
{
    public class StockHistoryRepository : GenericRepository<StockHistory>, IStockHistoryRepository
    {
        public StockHistoryRepository(BadmintonDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<StockHistory>> GetByProductVariantIdAsync(Guid productVariantId)
        {
            return await _dbSet
                .Include(sh => sh.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .Include(sh => sh.CreatedByUser)
                .Where(sh => sh.ProductVariantId == productVariantId)
                .OrderByDescending(sh => sh.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockHistory>> GetByTransactionTypeAsync(StockTransactionType transactionType)
        {
            return await _dbSet
                .Include(sh => sh.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .Include(sh => sh.CreatedByUser)
                .Where(sh => sh.TransactionType == transactionType)
                .OrderByDescending(sh => sh.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockHistory>> GetByReferenceCodeAsync(string referenceCode)
        {
            return await _dbSet
                .Include(sh => sh.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .Include(sh => sh.CreatedByUser)
                .Where(sh => sh.ReferenceCode == referenceCode)
                .OrderByDescending(sh => sh.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockHistory>> GetByReferenceIdAsync(Guid referenceId)
        {
            return await _dbSet
                .Include(sh => sh.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .Include(sh => sh.CreatedByUser)
                .Where(sh => sh.ReferenceId == referenceId)
                .OrderByDescending(sh => sh.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockHistory>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            return await _dbSet
                .Include(sh => sh.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .Include(sh => sh.CreatedByUser)
                .Where(sh => sh.CreatedAt >= fromDate && sh.CreatedAt <= toDate)
                .OrderByDescending(sh => sh.CreatedAt)
                .ToListAsync();
        }

        public async Task<(IEnumerable<StockHistory> Items, int TotalCount)> SearchStockHistoriesAsync(
            Guid? productVariantId,
            StockTransactionType? transactionType,
            string? referenceCode,
            DateTime? fromDate,
            DateTime? toDate,
            int page,
            int pageSize)
        {
            var query = _dbSet
                .Include(sh => sh.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .Include(sh => sh.CreatedByUser)
                .AsQueryable();

            // L?c theo variant s?n ph?m
            if (productVariantId.HasValue)
            {
                query = query.Where(sh => sh.ProductVariantId == productVariantId.Value);
            }

            // L?c theo lo?i giao d?ch
            if (transactionType.HasValue)
            {
                query = query.Where(sh => sh.TransactionType == transactionType.Value);
            }

            // L?c theo mã tham chi?u
            if (!string.IsNullOrWhiteSpace(referenceCode))
            {
                query = query.Where(sh => sh.ReferenceCode != null && sh.ReferenceCode.Contains(referenceCode));
            }

            // L?c theo kho?ng th?i gian
            if (fromDate.HasValue)
            {
                query = query.Where(sh => sh.CreatedAt >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(sh => sh.CreatedAt <= toDate.Value);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(sh => sh.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<StockHistory?> GetLatestByProductVariantIdAsync(Guid productVariantId)
        {
            return await _dbSet
                .Include(sh => sh.ProductVariant)
                .Include(sh => sh.CreatedByUser)
                .Where(sh => sh.ProductVariantId == productVariantId)
                .OrderByDescending(sh => sh.CreatedAt)
                .FirstOrDefaultAsync();
        }
    }
}
