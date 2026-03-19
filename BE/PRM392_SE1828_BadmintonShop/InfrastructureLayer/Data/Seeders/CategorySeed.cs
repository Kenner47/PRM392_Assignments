using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class CategorySeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<Category>().HasData(
            new Category
            {
                Id = SeedConstants.Category_Rackets,
                CategoryName = "Vợt cầu lông",
                Slug = "vot-cau-long",
                Description = "Danh mục vợt cầu lông chính hãng",
                ImageUrl = "/images/categories/rackets.png",
                CreatedAt = t,
                UpdatedAt = t
            },
            new Category
            {
                Id = SeedConstants.Category_Shoes,
                CategoryName = "Giày cầu lông",
                Slug = "giay-cau-long",
                Description = "Danh mục giày cầu lông bám sân, êm chân",
                ImageUrl = "/images/categories/shoes.png",
                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
