using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;
using static DomainLayer.Enums.GeneralEnum;

namespace InfrastructureLayer.Data.Seeders;

public static class OrderSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<Order>().HasData(
            new Order
            {
                Id = SeedConstants.Order_Admin_Completed,
                UserId = SeedConstants.User_Admin,
                VoucherId = null,

                OrderNumber = "ORD-20260213-0001",
                Status = OrderStatus.Completed,

                RecipientName = "Admin",
                RecipientPhone = "0900000000",
                ShippingAddress = "01 Lê Duẩn, P. Bến Nghé, Q1, TP.HCM",

                Subtotal = 1700000m,
                ShippingFee = 0m,
                DiscountAmount = 0m,
                TotalAmount = 1700000m,

                PaymentMethod = PaymentMethod.COD,
                PaymentStatus = PaymentStatus.Paid,

                Notes = "",
                CancelledReason = "",
                CancelledAt = null,

                CreatedAt = t,
                UpdatedAt = t
            },
            new Order
            {
                Id = SeedConstants.Order_User_Pending,
                UserId = SeedConstants.User_Test,
                VoucherId = SeedConstants.Voucher_WELCOME10,

                OrderNumber = "ORD-20260213-0002",
                Status = OrderStatus.Pending,

                RecipientName = "Test User",
                RecipientPhone = "0911111111",
                ShippingAddress = "123 Nam Kỳ Khởi Nghĩa, Q3, TP.HCM",

                Subtotal = 3900000m,
                ShippingFee = 30000m,
                DiscountAmount = 100000m,
                TotalAmount = 3830000m,

                PaymentMethod = PaymentMethod.COD,
                PaymentStatus = PaymentStatus.Pending,

                Notes = "",
                CancelledReason = "",
                CancelledAt = null,

                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
