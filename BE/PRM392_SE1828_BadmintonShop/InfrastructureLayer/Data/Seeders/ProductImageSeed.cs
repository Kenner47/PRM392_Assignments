using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class ProductImageSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<ProductImage>().HasData(
            new ProductImage
            {
                Id = SeedConstants.Img_Astrox_1,
                ProductId = SeedConstants.Product_Astrox88D,
                ImageUrl = "/images/products/astrox88d-1.png",
                AltText = "Astrox 88D - 1",
                DisplayOrder = 1,
                IsPrimary = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new ProductImage
            {
                Id = SeedConstants.Img_Astrox_2,
                ProductId = SeedConstants.Product_Astrox88D,
                ImageUrl = "/images/products/astrox88d-2.png",
                AltText = "Astrox 88D - 2",
                DisplayOrder = 2,
                IsPrimary = false,
                CreatedAt = t,
                UpdatedAt = t
            },

            new ProductImage
            {
                Id = SeedConstants.Img_Thruster_1,
                ProductId = SeedConstants.Product_ThrusterK,
                ImageUrl = "/images/products/thrusterk-1.png",
                AltText = "Thruster K - 1",
                DisplayOrder = 1,
                IsPrimary = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new ProductImage
            {
                Id = SeedConstants.Img_Thruster_2,
                ProductId = SeedConstants.Product_ThrusterK,
                ImageUrl = "/images/products/thrusterk-2.png",
                AltText = "Thruster K - 2",
                DisplayOrder = 2,
                IsPrimary = false,
                CreatedAt = t,
                UpdatedAt = t
            },

            new ProductImage
            {
                Id = SeedConstants.Img_LiningShoe_1,
                ProductId = SeedConstants.Product_LiningShoe,
                ImageUrl = "/images/products/lining-shoe-1.png",
                AltText = "Li-Ning Shoes - 1",
                DisplayOrder = 1,
                IsPrimary = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new ProductImage
            {
                Id = SeedConstants.Img_LiningShoe_2,
                ProductId = SeedConstants.Product_LiningShoe,
                ImageUrl = "/images/products/lining-shoe-2.png",
                AltText = "Li-Ning Shoes - 2",
                DisplayOrder = 2,
                IsPrimary = false,
                CreatedAt = t,
                UpdatedAt = t
            },

            new ProductImage
            {
                Id = SeedConstants.Img_MizunoShoe_1,
                ProductId = SeedConstants.Product_MizunoShoe,
                ImageUrl = "/images/products/mizuno-shoe-1.png",
                AltText = "Mizuno Shoes - 1",
                DisplayOrder = 1,
                IsPrimary = true,
                CreatedAt = t,
                UpdatedAt = t
            },
            new ProductImage
            {
                Id = SeedConstants.Img_MizunoShoe_2,
                ProductId = SeedConstants.Product_MizunoShoe,
                ImageUrl = "/images/products/mizuno-shoe-2.png",
                AltText = "Mizuno Shoes - 2",
                DisplayOrder = 2,
                IsPrimary = false,
                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
