using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class ProductSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = SeedConstants.Product_Astrox88D,
                CategoryId = SeedConstants.Category_Rackets,
                BrandId = SeedConstants.Brand_Yonex,
                ProductName = "Yonex Astrox 88D Pro",
                Slug = "yonex-astrox-88d-pro",
                Description = "Vợt tấn công mạnh, đầm tay, ổn định.",
                BasePrice = 3900000m,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new Product
            {
                Id = SeedConstants.Product_ThrusterK,
                CategoryId = SeedConstants.Category_Rackets,
                BrandId = SeedConstants.Brand_Victor,
                ProductName = "Victor Thruster K",
                Slug = "victor-thruster-k",
                Description = "Vợt công thủ toàn diện, lực tốt.",
                BasePrice = 3200000m,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new Product
            {
                Id = SeedConstants.Product_LiningShoe,
                CategoryId = SeedConstants.Category_Shoes,
                BrandId = SeedConstants.Brand_Lining,
                ProductName = "Li-Ning Badminton Shoes",
                Slug = "li-ning-badminton-shoes",
                Description = "Giày bám sân, nhẹ, hỗ trợ cổ chân.",
                BasePrice = 1500000m,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new Product
            {
                Id = SeedConstants.Product_MizunoShoe,
                CategoryId = SeedConstants.Category_Shoes,
                BrandId = SeedConstants.Brand_Mizuno,
                ProductName = "Mizuno Badminton Shoes",
                Slug = "mizuno-badminton-shoes",
                Description = "Giày êm, độ bền cao, phù hợp luyện tập.",
                BasePrice = 1700000m,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
