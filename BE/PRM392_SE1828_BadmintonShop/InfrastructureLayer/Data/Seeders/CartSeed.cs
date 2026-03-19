using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class CartSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<Cart>().HasData(
            new Cart
            {
                Id = SeedConstants.Cart_Admin,
                UserId = SeedConstants.User_Admin,
                CreatedAt = t,
                UpdatedAt = t
            },
            new Cart
            {
                Id = SeedConstants.Cart_User,
                UserId = SeedConstants.User_Test,
                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
