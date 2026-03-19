using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class BrandSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<Brand>().HasData(
            new Brand
            {
                Id = SeedConstants.Brand_Yonex,
                BrandName = "Yonex",
                Slug = "yonex",
                Description = "Thương hiệu hàng đầu từ Nhật Bản",
                LogoUrl = "/images/brands/yonex.png",
                Country = "Japan",
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new Brand
            {
                Id = SeedConstants.Brand_Victor,
                BrandName = "Victor",
                Slug = "victor",
                Description = "Thương hiệu nổi tiếng từ Đài Loan",
                LogoUrl = "/images/brands/victor.png",
                Country = "Taiwan",
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new Brand
            {
                Id = SeedConstants.Brand_Lining,
                BrandName = "Li-Ning",
                Slug = "li-ning",
                Description = "Thương hiệu cao cấp từ Trung Quốc",
                LogoUrl = "/images/brands/lining.png",
                Country = "China",
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new Brand
            {
                Id = SeedConstants.Brand_Mizuno,
                BrandName = "Mizuno",
                Slug = "mizuno",
                Description = "Thương hiệu thể thao từ Nhật Bản",
                LogoUrl = "/images/brands/mizuno.png",
                Country = "Japan",
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
