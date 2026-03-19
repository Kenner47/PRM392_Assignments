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
    public class StockImportRepository : GenericRepository<StockImport>, IStockImportRepository
    {
        public StockImportRepository(BadmintonDbContext context) : base(context)
        {
        }

        public async Task<StockImport?> GetByImportCodeAsync(string importCode)
        {
            return await _dbSet
                .Include(si => si.Supplier)
                .Include(si => si.CreatedByUser)
                .Include(si => si.StockImportDetails)
                    .ThenInclude(d => d.ProductVariant)
                        .ThenInclude(pv => pv.Product)
                .FirstOrDefaultAsync(si => si.ImportCode == importCode);
        }

        public async Task<StockImport?> GetByIdWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(si => si.Supplier)
                .Include(si => si.CreatedByUser)
                .Include(si => si.StockImportDetails)
                    .ThenInclude(d => d.ProductVariant)
                        .ThenInclude(pv => pv.Product)
                .FirstOrDefaultAsync(si => si.Id == id);
        }

        public async Task<IEnumerable<StockImport>> GetBySupplierIdAsync(Guid supplierId)
        {
            return await _dbSet
                .Include(si => si.Supplier)
                .Include(si => si.CreatedByUser)
                .Where(si => si.SupplierId == supplierId)
                .OrderByDescending(si => si.ImportDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockImport>> GetByStatusAsync(StockImportStatus status)
        {
            return await _dbSet
                .Include(si => si.Supplier)
                .Include(si => si.CreatedByUser)
                .Where(si => si.Status == status)
                .OrderByDescending(si => si.ImportDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockImport>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            return await _dbSet
                .Include(si => si.Supplier)
                .Include(si => si.CreatedByUser)
                .Where(si => si.ImportDate >= fromDate && si.ImportDate <= toDate)
                .OrderByDescending(si => si.ImportDate)
                .ToListAsync();
        }

        public async Task<(IEnumerable<StockImport> Items, int TotalCount)> SearchStockImportsAsync(
            string? importCode,
            Guid? supplierId,
            StockImportStatus? status,
            DateTime? fromDate,
            DateTime? toDate,
            int page,
            int pageSize)
        {
            var query = _dbSet
                .Include(si => si.Supplier)
                .Include(si => si.CreatedByUser)
                .AsQueryable();

            // L?c theo mã phi?u nh?p
            if (!string.IsNullOrWhiteSpace(importCode))
            {
                query = query.Where(si => si.ImportCode.Contains(importCode));
            }

            // L?c theo nhà cung c?p
            if (supplierId.HasValue)
            {
                query = query.Where(si => si.SupplierId == supplierId.Value);
            }

            // L?c theo tr?ng thái
            if (status.HasValue)
            {
                query = query.Where(si => si.Status == status.Value);
            }

            // L?c theo kho?ng th?i gian
            if (fromDate.HasValue)
            {
                query = query.Where(si => si.ImportDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(si => si.ImportDate <= toDate.Value);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(si => si.ImportDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<string> GenerateImportCodeAsync()
        {
            // Sinh mã phi?u nh?p theo format: IMP-yyyyMMdd-xxxx
            var today = DateTime.UtcNow;
            var datePrefix = today.ToString("yyyyMMdd");
            var prefix = $"IMP-{datePrefix}-";

            // Tìm s? th? t? l?n nh?t trong ngày
            var latestImport = await _dbSet
                .Where(si => si.ImportCode.StartsWith(prefix))
                .OrderByDescending(si => si.ImportCode)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (latestImport != null)
            {
                var lastNumberStr = latestImport.ImportCode.Replace(prefix, "");
                if (int.TryParse(lastNumberStr, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            return $"{prefix}{nextNumber:D4}";
        }
    }
}
