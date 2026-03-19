using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class VoucherSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<Voucher>().HasData(
            new Voucher
            {
                Id = SeedConstants.Voucher_WELCOME10,
                Code = "WELCOME10",
                Name = "Giảm 10% cho đơn đầu",
                Description = "Áp dụng cho khách hàng mới",
                DiscountAmount = 0m,
                DiscountPercentage = 10m,
                MinimumOrderAmount = 300000m,
                MaximumDiscountAmount = 100000m,
                UsageLimit = 1000,
                UsedCount = 0,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 12, 31),
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new Voucher
            {
                Id = SeedConstants.Voucher_FREESHIP,
                Code = "FREESHIP",
                Name = "Freeship 30K",
                Description = "Giảm trực tiếp phí ship tối đa 30K",
                DiscountAmount = 30000m,
                DiscountPercentage = 0m,
                MinimumOrderAmount = 200000m,
                MaximumDiscountAmount = 30000m,
                UsageLimit = 5000,
                UsedCount = 0,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 12, 31),
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
