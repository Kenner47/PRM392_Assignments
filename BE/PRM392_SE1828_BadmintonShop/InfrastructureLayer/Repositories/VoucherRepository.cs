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
    public class VoucherRepository : GenericRepository<Voucher>, IVoucherRepository
    {
        public VoucherRepository(BadmintonDbContext context) : base(context)
        {
        }

        public async Task<Voucher?> GetByCodeAsync(string code)
        {
            return await _dbSet.FirstOrDefaultAsync(v => v.Code == code);
        }

        public async Task<IEnumerable<Voucher>> GetActiveVouchersAsync()
        {
            var now = DateTime.UtcNow;
            return await _dbSet
                .Where(v => v.IsActive 
                    && v.StartDate <= now 
                    && v.EndDate >= now
                    && v.UsedCount < v.UsageLimit)
                .ToListAsync();
        }

        public async Task<bool> IsVoucherValidAsync(string code, decimal orderAmount)
        {
            var now = DateTime.UtcNow;
            var voucher = await _dbSet.FirstOrDefaultAsync(v => v.Code == code);

            if (voucher == null) return false;

            return voucher.IsActive
                && voucher.StartDate <= now
                && voucher.EndDate >= now
                && voucher.UsedCount < voucher.UsageLimit
                && orderAmount >= voucher.MinimumOrderAmount;
        }
    }
}
