using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class ReviewSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<Review>().HasData(
            new Review
            {
                Id = SeedConstants.Review_Admin_1,
                ProductId = SeedConstants.Product_MizunoShoe,
                UserId = SeedConstants.User_Admin,
                OrderId = SeedConstants.Order_Admin_Completed,

                Rating = 5,
                Comment = "Giày êm, bám sân tốt, đáng tiền.",
                IsVerifiedPurchase = true,
                IsApproved = true,

                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
