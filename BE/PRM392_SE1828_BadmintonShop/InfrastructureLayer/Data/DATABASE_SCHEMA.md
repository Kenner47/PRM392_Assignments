# Database Schema - Badminton Shop

## ?? Entities Overview

### Core Entities

#### 1. **User** - Qu?n lý ng??i dùng
- `Email` (unique): Email ??ng nh?p
- `Password`: M?t kh?u ?ã hash
- `FullName`: H? tên
- `Phone`: S? ?i?n tho?i
- `Address`: ??a ch? m?c ??nh
- `AvatarUrl`: Link ?nh ??i di?n
- `Role`: Admin/User/Guest
- `Status`: Active/Inactive/Suspended
- **Relations**: Orders, Addresses, Reviews, Cart

#### 2. **Category** - Danh m?c s?n ph?m
- `CategoryName`: Tên danh m?c (V?t, Giày, Áo, Qu?n, Ph? ki?n...)
- `Slug`: URL-friendly name
- `Description`: Mô t?
- `ImageUrl`: Hình ?nh danh m?c

#### 3. **Brand** - Th??ng hi?u
- `BrandName`: Tên th??ng hi?u (Yonex, Victor, Li-Ning...)
- `Slug`: URL-friendly name
- `Description`: Mô t?
- `LogoUrl`: Logo th??ng hi?u
- `Country`: Qu?c gia
- `IsActive`: Tr?ng thái ho?t ??ng

#### 4. **Product** - S?n ph?m
- `CategoryId`: FK to Category
- `BrandId`: FK to Brand
- `ProductName`: Tên s?n ph?m
- `Slug`: URL-friendly name
- `Description`: Mô t? chi ti?t
- `BasePrice`: Giá c? b?n
- `IsActive`: Tr?ng thái
- **Relations**: ProductVariants, ProductImages, Reviews

#### 5. **ProductVariant** - Bi?n th? s?n ph?m
- `ProductId`: FK to Product
- `Sku`: Mã SKU unique
- `Size`: Kích th??c (S, M, L, XL, 39, 40...)
- `Color`: Màu s?c
- `Weight`: Tr?ng l??ng (cho v?t: 3U, 4U, 5U...)
- `GripSize`: Size cán v?t (G4, G5...)
- `StringTension`: ?? c?ng dây (20-30 lbs...)
- `Speed`: T?c ?? v?t
- `Material`: Ch?t li?u
- `PriceAdjustment`: Chênh l?ch giá so v?i BasePrice
- `StockQuantity`: S? l??ng t?n kho
- `IsActive`: Tr?ng thái

#### 6. **ProductImage** - Hình ?nh s?n ph?m
- `ProductId`: FK to Product
- `ImageUrl`: Link hình ?nh
- `AltText`: Text thay th?
- `DisplayOrder`: Th? t? hi?n th?
- `IsPrimary`: ?nh chính hay không

#### 7. **Order** - ??n hàng
- `UserId`: FK to User
- `VoucherId`: FK to Voucher (nullable)
- `OrderNumber`: Mã ??n hàng unique
- `Status`: Pending/Confirmed/Processing/Shipping/Delivered/Completed/Cancelled/Returned
- `RecipientName`: Tên ng??i nh?n
- `RecipientPhone`: S?T ng??i nh?n
- `ShippingAddress`: ??a ch? giao hàng
- `Subtotal`: T?ng ti?n hàng
- `ShippingFee`: Phí v?n chuy?n
- `DiscountAmount`: S? ti?n gi?m giá
- `TotalAmount`: T?ng thanh toán
- `PaymentMethod`: Momo/VNPay
- `PaymentStatus`: Pending/Paid/Failed/Refunded/PartialRefund
- `Notes`: Ghi chú
- `CancelledReason`: Lý do h?y
- `CancelledAt`: Th?i gian h?y
- **Relations**: User, OrderDetails, Payment, Voucher

#### 8. **OrderDetail** - Chi ti?t ??n hàng
- `OrderId`: FK to Order
- `ProductVariantId`: FK to ProductVariant
- `ProductName`: Tên s?n ph?m (l?u l?i t?i th?i ?i?m ??t)
- `VariantInfo`: Thông tin bi?n th?
- `UnitPrice`: ??n giá
- `Quantity`: S? l??ng
- `Subtotal`: Thành ti?n

#### 9. **Payment** - Thanh toán
- `OrderId`: FK to Order (1-1)
- `TransactionId`: Mã giao d?ch t? payment gateway
- `PaymentMethod`: Momo/VNPay
- `Status`: Pending/Paid/Failed/Refunded
- `Amount`: S? ti?n
- `PaidAt`: Th?i gian thanh toán
- `ResponseData`: Response t? gateway
- `Notes`: Ghi chú

#### 10. **Cart** - Gi? hàng
- `UserId`: FK to User (1-1)
- **Relations**: CartItems

#### 11. **CartItem** - Item trong gi? hàng
- `CartId`: FK to Cart
- `ProductVariantId`: FK to ProductVariant
- `Quantity`: S? l??ng
- **Constraint**: Unique (CartId, ProductVariantId)

#### 12. **Review** - ?ánh giá s?n ph?m
- `ProductId`: FK to Product
- `UserId`: FK to User
- `OrderId`: FK to Order (nullable)
- `Rating`: 1-5 sao
- `Comment`: Bình lu?n
- `IsVerifiedPurchase`: ?ã mua hàng ch?a
- `IsApproved`: Admin duy?t ch?a

#### 13. **Address** - ??a ch? giao hàng
- `UserId`: FK to User
- `RecipientName`: Tên ng??i nh?n
- `Phone`: S?T
- `Province`: T?nh/TP
- `District`: Qu?n/Huy?n
- `Ward`: Ph??ng/Xã
- `DetailAddress`: S? nhà, ???ng
- `IsDefault`: ??a ch? m?c ??nh

#### 14. **Voucher** - Mã gi?m giá
- `Code`: Mã voucher unique
- `Name`: Tên voucher
- `Description`: Mô t?
- `DiscountAmount`: Gi?m c? ??nh
- `DiscountPercentage`: Gi?m %
- `MinimumOrderAmount`: ??n t?i thi?u
- `MaximumDiscountAmount`: Gi?m t?i ?a
- `UsageLimit`: Gi?i h?n s? d?ng
- `UsedCount`: ?ã dùng bao nhiêu
- `StartDate`: Ngày b?t ??u
- `EndDate`: Ngày k?t thúc
- `IsActive`: Tr?ng thái

### BaseEntity
T?t c? entities ??u k? th?a t? BaseEntity:
- `Id` (Guid): Primary Key
- `CreatedAt` (DateTime): Ngày t?o
- `UpdatedAt` (DateTime): Ngày c?p nh?t

## ?? Enums

### UserRoleEnum
- Admin = 1
- User = 2
- Guest = 3

### UserStatusEnum
- Active = 1
- Inactive = 2
- Suspended = 3

### OrderStatus
- Pending
- Confirmed
- Processing
- Shipping
- Delivered
- Completed
- Cancelled
- Returned

### PaymentMethod
- Momo
- VNPay

### PaymentStatus
- Pending
- Paid
- Failed
- Refunded
- PartialRefund

## ??? Database Relationships

```
User (1) ----< (*) Order
User (1) ----< (*) Address
User (1) ----< (*) Review
User (1) ---- (1) Cart

Category (1) ----< (*) Product
Brand (1) ----< (*) Product

Product (1) ----< (*) ProductVariant
Product (1) ----< (*) ProductImage
Product (1) ----< (*) Review

Order (1) ----< (*) OrderDetail
Order (1) ---- (1) Payment
Order (1) ---- (0..1) Voucher

Cart (1) ----< (*) CartItem

ProductVariant (1) ----< (*) CartItem
ProductVariant (1) ----< (*) OrderDetail
```

## ?? Index Strategy

### Unique Indexes
- Users.Email
- Categories.Slug
- Brands.Slug
- Products.Slug
- ProductVariants.Sku
- Orders.OrderNumber
- Vouchers.Code
- Carts.UserId
- CartItems(CartId, ProductVariantId)

### Performance Indexes
- Reviews(ProductId, IsApproved)
- Addresses(UserId, IsDefault)
- Vouchers(IsActive, StartDate, EndDate)

## ?? Migration Commands

```bash
# Add migration
dotnet ef migrations add InitialCreate --project InfrastructureLayer --startup-project ControllerLayer

# Update database
dotnet ef database update --project InfrastructureLayer --startup-project ControllerLayer

# Remove last migration
dotnet ef migrations remove --project InfrastructureLayer --startup-project ControllerLayer
```

## ?? Notes for Mobile App Development

1. **Product Search**: Có th? tìm theo CategoryId, BrandId, ProductName
2. **Cart Management**: M?i user có 1 cart, cart có nhi?u items
3. **Order Flow**: 
   - T?o order t? cart
   - Ch?n address ho?c nh?p m?i
   - Áp d?ng voucher (n?u có)
   - Ch?n payment method
   - T?o payment record
4. **Review System**: Ch? user ?ã mua (IsVerifiedPurchase) m?i ???c ?ánh giá
5. **Stock Management**: Check StockQuantity tr??c khi cho vào cart/order
6. **Price Calculation**: FinalPrice = BasePrice + PriceAdjustment

## ?? Security Considerations

- Password ph?i ???c hash (BCrypt recommended)
- Validate voucher dates và usage limits
- Check stock before creating order
- Verify payment callback from Momo/VNPay
- Only allow verified purchase reviews
