using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;
using static DomainLayer.Enums.GeneralEnum;

namespace InfrastructureLayer.Data.Seeders;

public static class PaymentSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<Payment>().HasData(
            new Payment
            {
                Id = SeedConstants.Payment_Admin_1,
                OrderId = SeedConstants.Order_Admin_Completed,

                TransactionId = "TXN-DEMO-0001",
                PaymentMethod = PaymentMethod.COD,
                Status = PaymentStatus.Paid,

                Amount = 1700000m,
                PaidAt = t,

                ResponseData = "{}",
                Notes = "",

                CreatedAt = t,
                UpdatedAt = t
            },
            new Payment
            {
                Id = SeedConstants.Payment_User_1,
                OrderId = SeedConstants.Order_User_Pending,

                TransactionId = "TXN-DEMO-0002",
                PaymentMethod = PaymentMethod.COD,
                Status = PaymentStatus.Pending,

                Amount = 3830000m,
                PaidAt = null,

                ResponseData = "{}",
                Notes = "",

                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
