using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class CartItemSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<CartItem>().HasData(
            new CartItem
            {
                Id = SeedConstants.CartItem_1,
                CartId = SeedConstants.Cart_User,
                ProductVariantId = SeedConstants.Variant_Astrox_4U_G5,
                Quantity = 1,
                CreatedAt = t,
                UpdatedAt = t
            },
            new CartItem
            {
                Id = SeedConstants.CartItem_2,
                CartId = SeedConstants.Cart_User,
                ProductVariantId = SeedConstants.Variant_Lining_41_Black,
                Quantity = 1,
                CreatedAt = t,
                UpdatedAt = t
            },
            new CartItem
            {
                Id = SeedConstants.CartItem_3,
                CartId = SeedConstants.Cart_Admin,
                ProductVariantId = SeedConstants.Variant_Thruster_4U_G5,
                Quantity = 2,
                CreatedAt = t,
                UpdatedAt = t
            },
            new CartItem
            {
                Id = SeedConstants.CartItem_4,
                CartId = SeedConstants.Cart_Admin,
                ProductVariantId = SeedConstants.Variant_Mizuno_42_White,
                Quantity = 1,
                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
