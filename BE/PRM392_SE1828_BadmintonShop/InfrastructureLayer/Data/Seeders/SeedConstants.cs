using System;

namespace InfrastructureLayer.Data.Seeders;

public static class SeedConstants
{
    // cố định thời gian seed để dễ nhìn (DB có default GETUTCDATE vẫn ok)
    public static readonly DateTime SeedTimeUtc =
        new DateTime(2026, 2, 13, 0, 0, 0, DateTimeKind.Utc);

    // ===== DEFAULT PASSWORDS =====
    // Password gốc để dễ nhớ khi đăng nhập test
    public const string DefaultPasswordPlain = "123456";
    
    // Password đã hash bằng BCrypt - KHÔNG ĐƯỢC THAY ĐỔI
    // Được generate bằng: BCrypt.Net.BCrypt.HashPassword("123456")
    public const string DefaultPasswordHashed = "$2a$11$EqYkrLLbEFkCPWdjJaBDGOrY8aPr7i6uvS1JpS9ZJ8iz73ltSaP7K";

    // ===== USERS =====
    public static readonly Guid User_Admin = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid User_Test = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid User_Supplier = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01");

    // ===== BRANDS =====
    public static readonly Guid Brand_Yonex = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid Brand_Victor = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid Brand_Lining = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid Brand_Mizuno = Guid.Parse("44444444-4444-4444-4444-444444444444");

    // ===== CATEGORIES =====
    public static readonly Guid Category_Rackets = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
    public static readonly Guid Category_Shoes = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");

    // ===== VOUCHERS =====
    public static readonly Guid Voucher_WELCOME10 = Guid.Parse("12121212-1212-1212-1212-121212121212");
    public static readonly Guid Voucher_FREESHIP = Guid.Parse("34343434-3434-3434-3434-343434343434");

    // ===== PRODUCTS =====
    public static readonly Guid Product_Astrox88D = Guid.Parse("abababab-abab-abab-abab-abababababab");
    public static readonly Guid Product_ThrusterK = Guid.Parse("cdcdcdcd-cdcd-cdcd-cdcd-cdcdcdcdcdcd");
    public static readonly Guid Product_LiningShoe = Guid.Parse("efefefef-efef-efef-efef-efefefefefef");
    public static readonly Guid Product_MizunoShoe = Guid.Parse("98989898-9898-9898-9898-989898989898");

    // ===== PRODUCT VARIANTS =====
    public static readonly Guid Variant_Astrox_4U_G5 = Guid.Parse("11110000-0000-0000-0000-000000000001");
    public static readonly Guid Variant_Astrox_3U_G4 = Guid.Parse("11110000-0000-0000-0000-000000000002");
    public static readonly Guid Variant_Thruster_4U_G5 = Guid.Parse("11110000-0000-0000-0000-000000000003");
    public static readonly Guid Variant_Thruster_3U_G4 = Guid.Parse("11110000-0000-0000-0000-000000000004");
    public static readonly Guid Variant_Lining_41_Black = Guid.Parse("11110000-0000-0000-0000-000000000005");
    public static readonly Guid Variant_Lining_42_White = Guid.Parse("11110000-0000-0000-0000-000000000006");
    public static readonly Guid Variant_Mizuno_41_Black = Guid.Parse("11110000-0000-0000-0000-000000000007");
    public static readonly Guid Variant_Mizuno_42_White = Guid.Parse("11110000-0000-0000-0000-000000000008");

    // ===== PRODUCT IMAGES =====
    public static readonly Guid Img_Astrox_1 = Guid.Parse("22220000-0000-0000-0000-000000000001");
    public static readonly Guid Img_Astrox_2 = Guid.Parse("22220000-0000-0000-0000-000000000002");
    public static readonly Guid Img_Thruster_1 = Guid.Parse("22220000-0000-0000-0000-000000000003");
    public static readonly Guid Img_Thruster_2 = Guid.Parse("22220000-0000-0000-0000-000000000004");
    public static readonly Guid Img_LiningShoe_1 = Guid.Parse("22220000-0000-0000-0000-000000000005");
    public static readonly Guid Img_LiningShoe_2 = Guid.Parse("22220000-0000-0000-0000-000000000006");
    public static readonly Guid Img_MizunoShoe_1 = Guid.Parse("22220000-0000-0000-0000-000000000007");
    public static readonly Guid Img_MizunoShoe_2 = Guid.Parse("22220000-0000-0000-0000-000000000008");

    // ===== CARTS =====
    public static readonly Guid Cart_Admin = Guid.Parse("56565656-5656-5656-5656-565656565656");
    public static readonly Guid Cart_User = Guid.Parse("78787878-7878-7878-7878-787878787878");

    // ===== CART ITEMS =====
    public static readonly Guid CartItem_1 = Guid.Parse("33330000-0000-0000-0000-000000000001");
    public static readonly Guid CartItem_2 = Guid.Parse("33330000-0000-0000-0000-000000000002");
    public static readonly Guid CartItem_3 = Guid.Parse("33330000-0000-0000-0000-000000000003");
    public static readonly Guid CartItem_4 = Guid.Parse("33330000-0000-0000-0000-000000000004");

    // ===== ADDRESSES =====
    public static readonly Guid Address_Admin_Default = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
    public static readonly Guid Address_User_Default = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");

    // ===== ORDERS =====
    public static readonly Guid Order_Admin_Completed = Guid.Parse("44440000-0000-0000-0000-000000000001");
    public static readonly Guid Order_User_Pending = Guid.Parse("44440000-0000-0000-0000-000000000002");

    // ===== ORDER DETAILS =====
    public static readonly Guid OrderDetail_Admin_1 = Guid.Parse("55550000-0000-0000-0000-000000000001");
    public static readonly Guid OrderDetail_User_1 = Guid.Parse("55550000-0000-0000-0000-000000000002");

    // ===== PAYMENTS =====
    public static readonly Guid Payment_Admin_1 = Guid.Parse("66660000-0000-0000-0000-000000000001");
    public static readonly Guid Payment_User_1 = Guid.Parse("66660000-0000-0000-0000-000000000002");

    // ===== REVIEWS =====
    public static readonly Guid Review_Admin_1 = Guid.Parse("77770000-0000-0000-0000-000000000001");
}
