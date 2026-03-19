using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;
using static DomainLayer.Enums.GeneralEnum;

namespace InfrastructureLayer.Data.Seeders;

public static class UserSeed
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var t = SeedConstants.SeedTimeUtc;
        
        // Password: "123456" (xem SeedConstants.DefaultPasswordPlain)
        var password = SeedConstants.DefaultPasswordHashed;

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = SeedConstants.User_Admin,
                Email = "admin@gmail.com",
                Password = password,

                FullName = "Admin",
                Phone = "0900000000",
                Address = "HCM",
                AvatarUrl = null,

                Role = UserRoleEnum.Admin,
                Status = UserStatusEnum.Active,

                AuthProvider = "Local",
                GoogleId = null,

                RefreshToken = null,
                RefreshTokenExpiryTime = null,

                CreatedAt = t,
                UpdatedAt = t
            },
            new User
            {
                Id = SeedConstants.User_Test,
                Email = "user1@gmail.com",
                Password = password,

                FullName = "Test User",
                Phone = "0911111111",
                Address = "HCM",
                AvatarUrl = null,

                Role = UserRoleEnum.User,
                Status = UserStatusEnum.Active,

                AuthProvider = "Local",
                GoogleId = null,

                RefreshToken = null,
                RefreshTokenExpiryTime = null,

                CreatedAt = t,
                UpdatedAt = t
            },
            new User
            {
                Id = SeedConstants.User_Supplier,
                Email = "supplier@gmail.com",
                Password = password,

                FullName = "Nhà cung cấp Yonex",
                Phone = "0922222222",
                Address = "HCM",
                AvatarUrl = null,

                Role = UserRoleEnum.Supplier,
                Status = UserStatusEnum.Active,

                AuthProvider = "Local",
                GoogleId = null,

                CompanyName = "Yonex Vietnam",
                TaxCode = "0123456789",
                ContactPerson = "Nguyễn Văn A",

                RefreshToken = null,
                RefreshTokenExpiryTime = null,

                CreatedAt = t,
                UpdatedAt = t
            }
        );
    }
}
