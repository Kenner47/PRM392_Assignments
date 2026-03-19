using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class AddressSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;

        modelBuilder.Entity<Address>().HasData(
            new Address
            {
                Id = SeedConstants.Address_Admin_Default,
                UserId = SeedConstants.User_Admin,

                RecipientName = "Admin",
                Phone = "0900000000",
                Province = "TP. Hồ Chí Minh",
                District = "Quận 1",
                Ward = "Phường Bến Nghé",
                DetailAddress = "01 Lê Duẩn",
                IsDefault = true,

                CreatedAt = t,
                UpdatedAt = t
            },
            new Address
            {
                Id = SeedConstants.Address_User_Default,
                UserId = SeedConstants.User_Test,

                RecipientName = "Test User",
                Phone = "0911111111",
                Province = "TP. Hồ Chí Minh",
                District = "Quận 3",
                Ward = "Phường Võ Thị Sáu",
                DetailAddress = "123 Nam Kỳ Khởi Nghĩa",
                IsDefault = true,

                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
