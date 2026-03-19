using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class ProductVariantSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<ProductVariant>().HasData(
            // Astrox
            new ProductVariant
            {
                Id = SeedConstants.Variant_Astrox_4U_G5,
                ProductId = SeedConstants.Product_Astrox88D,
                Sku = "YONEX-AX88D-4U-G5",
                Size = "4U",
                Color = "Black/Orange",
                Weight = "4U",
                GripSize = "G5",
                StringTension = "24-28 lbs",
                Speed = "8",
                Material = "Graphite",
                PriceAdjustment = 0m,
                StockQuantity = 10,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new ProductVariant
            {
                Id = SeedConstants.Variant_Astrox_3U_G4,
                ProductId = SeedConstants.Product_Astrox88D,
                Sku = "YONEX-AX88D-3U-G4",
                Size = "3U",
                Color = "Black/Orange",
                Weight = "3U",
                GripSize = "G4",
                StringTension = "24-28 lbs",
                Speed = "8",
                Material = "Graphite",
                PriceAdjustment = 100000m,
                StockQuantity = 5,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },

            // Thruster
            new ProductVariant
            {
                Id = SeedConstants.Variant_Thruster_4U_G5,
                ProductId = SeedConstants.Product_ThrusterK,
                Sku = "VICTOR-TK-4U-G5",
                Size = "4U",
                Color = "Blue",
                Weight = "4U",
                GripSize = "G5",
                StringTension = "24-28 lbs",
                Speed = "7",
                Material = "Graphite",
                PriceAdjustment = 0m,
                StockQuantity = 12,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new ProductVariant
            {
                Id = SeedConstants.Variant_Thruster_3U_G4,
                ProductId = SeedConstants.Product_ThrusterK,
                Sku = "VICTOR-TK-3U-G4",
                Size = "3U",
                Color = "Blue",
                Weight = "3U",
                GripSize = "G4",
                StringTension = "24-28 lbs",
                Speed = "7",
                Material = "Graphite",
                PriceAdjustment = 80000m,
                StockQuantity = 6,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },

            // Li-Ning Shoes (fill required string fields)
            new ProductVariant
            {
                Id = SeedConstants.Variant_Lining_41_Black,
                ProductId = SeedConstants.Product_LiningShoe,
                Sku = "LINING-SHOE-41-BLK",
                Size = "41",
                Color = "Black",
                Weight = "N/A",
                GripSize = "N/A",
                StringTension = "N/A",
                Speed = "N/A",
                Material = "Synthetic",
                PriceAdjustment = 0m,
                StockQuantity = 20,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new ProductVariant
            {
                Id = SeedConstants.Variant_Lining_42_White,
                ProductId = SeedConstants.Product_LiningShoe,
                Sku = "LINING-SHOE-42-WHT",
                Size = "42",
                Color = "White",
                Weight = "N/A",
                GripSize = "N/A",
                StringTension = "N/A",
                Speed = "N/A",
                Material = "Synthetic",
                PriceAdjustment = 0m,
                StockQuantity = 18,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },

            // Mizuno Shoes
            new ProductVariant
            {
                Id = SeedConstants.Variant_Mizuno_41_Black,
                ProductId = SeedConstants.Product_MizunoShoe,
                Sku = "MIZUNO-SHOE-41-BLK",
                Size = "41",
                Color = "Black",
                Weight = "N/A",
                GripSize = "N/A",
                StringTension = "N/A",
                Speed = "N/A",
                Material = "Synthetic",
                PriceAdjustment = 0m,
                StockQuantity = 16,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new ProductVariant
            {
                Id = SeedConstants.Variant_Mizuno_42_White,
                ProductId = SeedConstants.Product_MizunoShoe,
                Sku = "MIZUNO-SHOE-42-WHT",
                Size = "42",
                Color = "White",
                Weight = "N/A",
                GripSize = "N/A",
                StringTension = "N/A",
                Speed = "N/A",
                Material = "Synthetic",
                PriceAdjustment = 0m,
                StockQuantity = 14,
                IsActive = true,
                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
