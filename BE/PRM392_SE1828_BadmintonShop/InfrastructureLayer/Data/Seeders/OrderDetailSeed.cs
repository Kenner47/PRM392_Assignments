using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class OrderDetailSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<OrderDetail>().HasData(
            new OrderDetail
            {
                Id = SeedConstants.OrderDetail_Admin_1,
                OrderId = SeedConstants.Order_Admin_Completed,
                ProductVariantId = SeedConstants.Variant_Mizuno_42_White,

                ProductName = "Mizuno Badminton Shoes",
                VariantInfo = "Size 42 / White",
                UnitPrice = 1700000m,
                Quantity = 1,
                Subtotal = 1700000m,

                CreatedAt = t,
                UpdatedAt = t
            },
            new OrderDetail
            {
                Id = SeedConstants.OrderDetail_User_1,
                OrderId = SeedConstants.Order_User_Pending,
                ProductVariantId = SeedConstants.Variant_Astrox_4U_G5,

                ProductName = "Yonex Astrox 88D Pro",
                VariantInfo = "4U / G5 / Black/Orange",
                UnitPrice = 3900000m,
                Quantity = 1,
                Subtotal = 3900000m,

                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
