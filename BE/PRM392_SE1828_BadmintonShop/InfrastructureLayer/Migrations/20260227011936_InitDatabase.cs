using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InfrastructureLayer.Migrations
{
    /// <inheritdoc />
    public partial class InitDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    BrandName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvatarUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Role = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TaxCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vouchers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DiscountPercentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    MinimumOrderAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MaximumDiscountAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    UsageLimit = table.Column<int>(type: "int", nullable: false),
                    UsedCount = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vouchers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BrandId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BasePrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Addresses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecipientName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Province = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    District = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ward = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DetailAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Addresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Addresses_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Carts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockImports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    ImportCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImportDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockImports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockImports_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockImports_Users_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VoucherId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RecipientName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RecipientPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ShippingAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ShippingFee = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    PaymentStatus = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CancelledReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Vouchers_VoucherId",
                        column: x => x.VoucherId,
                        principalTable: "Vouchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductImages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AltText = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductImages_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductVariants",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Sku = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Size = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Weight = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    GripSize = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    StringTension = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Speed = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Material = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PriceAdjustment = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductVariants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductVariants_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResponseData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsVerifiedPurchase = table.Column<bool>(type: "bit", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    CartId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductVariantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_ProductVariants_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalTable: "ProductVariants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductVariantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    VariantInfo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_ProductVariants_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalTable: "ProductVariants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    ProductVariantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    QuantityChange = table.Column<int>(type: "int", nullable: false),
                    StockBefore = table.Column<int>(type: "int", nullable: false),
                    StockAfter = table.Column<int>(type: "int", nullable: false),
                    ReferenceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReferenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockHistories_ProductVariants_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalTable: "ProductVariants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockHistories_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockImportDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    StockImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductVariantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockImportDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockImportDetails_ProductVariants_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalTable: "ProductVariants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockImportDetails_StockImports_StockImportId",
                        column: x => x.StockImportId,
                        principalTable: "StockImports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "BrandName", "Country", "CreatedAt", "Description", "IsActive", "LogoUrl", "Slug", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Yonex", "Japan", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Thương hiệu hàng đầu từ Nhật Bản", true, "/images/brands/yonex.png", "yonex", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Victor", "Taiwan", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Thương hiệu nổi tiếng từ Đài Loan", true, "/images/brands/victor.png", "victor", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Li-Ning", "China", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Thương hiệu cao cấp từ Trung Quốc", true, "/images/brands/lining.png", "li-ning", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "Mizuno", "Japan", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Thương hiệu thể thao từ Nhật Bản", true, "/images/brands/mizuno.png", "mizuno", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CategoryName", "CreatedAt", "Description", "ImageUrl", "Slug", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), "Vợt cầu lông", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Danh mục vợt cầu lông chính hãng", "/images/categories/rackets.png", "vot-cau-long", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"), "Giày cầu lông", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Danh mục giày cầu lông bám sân, êm chân", "/images/categories/shoes.png", "giay-cau-long", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Address", "AvatarUrl", "CompanyName", "ContactPerson", "CreatedAt", "Email", "FullName", "Password", "Phone", "RefreshToken", "RefreshTokenExpiryTime", "Role", "Status", "TaxCode", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "HCM", null, null, null, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "admin@gmail.com", "Admin", "$2a$11$3NBKQXMy5R3jWJ6G.SIgfekyiTXrpt4pT9O9sEEULRPi4aRydMOfi", "0900000000", null, null, 1, 1, null, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "HCM", null, null, null, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "user1@gmail.com", "Test User", "<$2a$11$oIOdA4wcMDKtM7bBFcPpnOJ6Xn1sLLpjYYdgyXFd3ALyAZYSegcsi>", "0911111111", null, null, 2, 1, null, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Vouchers",
                columns: new[] { "Id", "Code", "CreatedAt", "Description", "DiscountAmount", "DiscountPercentage", "EndDate", "IsActive", "MaximumDiscountAmount", "MinimumOrderAmount", "Name", "StartDate", "UpdatedAt", "UsageLimit", "UsedCount" },
                values: new object[,]
                {
                    { new Guid("12121212-1212-1212-1212-121212121212"), "WELCOME10", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Áp dụng cho khách hàng mới", 0m, 10m, new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 100000m, 300000m, "Giảm 10% cho đơn đầu", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 1000, 0 },
                    { new Guid("34343434-3434-3434-3434-343434343434"), "FREESHIP", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Giảm trực tiếp phí ship tối đa 30K", 30000m, 0m, new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 30000m, 200000m, "Freeship 30K", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 5000, 0 }
                });

            migrationBuilder.InsertData(
                table: "Addresses",
                columns: new[] { "Id", "CreatedAt", "DetailAddress", "District", "IsDefault", "Phone", "Province", "RecipientName", "UpdatedAt", "UserId", "Ward" },
                values: new object[,]
                {
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "01 Lê Duẩn", "Quận 1", true, "0900000000", "TP. Hồ Chí Minh", "Admin", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Phường Bến Nghé" },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "123 Nam Kỳ Khởi Nghĩa", "Quận 3", true, "0911111111", "TP. Hồ Chí Minh", "Test User", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Phường Võ Thị Sáu" }
                });

            migrationBuilder.InsertData(
                table: "Carts",
                columns: new[] { "Id", "CreatedAt", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { new Guid("56565656-5656-5656-5656-565656565656"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("78787878-7878-7878-7878-787878787878"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CancelledAt", "CancelledReason", "CreatedAt", "DiscountAmount", "Notes", "OrderNumber", "PaymentMethod", "PaymentStatus", "RecipientName", "RecipientPhone", "ShippingAddress", "ShippingFee", "Status", "Subtotal", "TotalAmount", "UpdatedAt", "UserId", "VoucherId" },
                values: new object[,]
                {
                    { new Guid("44440000-0000-0000-0000-000000000001"), null, "", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 0m, "", "ORD-20260213-0001", 2, 1, "Admin", "0900000000", "01 Lê Duẩn, P. Bến Nghé, Q1, TP.HCM", 0m, 5, 1700000m, 1700000m, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), null },
                    { new Guid("44440000-0000-0000-0000-000000000002"), null, "", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 100000m, "", "ORD-20260213-0002", 2, 0, "Test User", "0911111111", "123 Nam Kỳ Khởi Nghĩa, Q3, TP.HCM", 30000m, 0, 3900000m, 3830000m, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("12121212-1212-1212-1212-121212121212") }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BasePrice", "BrandId", "CategoryId", "CreatedAt", "Description", "IsActive", "ProductName", "Slug", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("98989898-9898-9898-9898-989898989898"), 1700000m, new Guid("44444444-4444-4444-4444-444444444444"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Giày êm, độ bền cao, phù hợp luyện tập.", true, "Mizuno Badminton Shoes", "mizuno-badminton-shoes", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("abababab-abab-abab-abab-abababababab"), 3900000m, new Guid("11111111-1111-1111-1111-111111111111"), new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Vợt tấn công mạnh, đầm tay, ổn định.", true, "Yonex Astrox 88D Pro", "yonex-astrox-88d-pro", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("cdcdcdcd-cdcd-cdcd-cdcd-cdcdcdcdcdcd"), 3200000m, new Guid("22222222-2222-2222-2222-222222222222"), new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Vợt công thủ toàn diện, lực tốt.", true, "Victor Thruster K", "victor-thruster-k", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("efefefef-efef-efef-efef-efefefefefef"), 1500000m, new Guid("33333333-3333-3333-3333-333333333333"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Giày bám sân, nhẹ, hỗ trợ cổ chân.", true, "Li-Ning Badminton Shoes", "li-ning-badminton-shoes", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "CreatedAt", "Notes", "OrderId", "PaidAt", "PaymentMethod", "ResponseData", "Status", "TransactionId", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("66660000-0000-0000-0000-000000000001"), 1700000m, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "", new Guid("44440000-0000-0000-0000-000000000001"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 2, "{}", 1, "TXN-DEMO-0001", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("66660000-0000-0000-0000-000000000002"), 3830000m, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "", new Guid("44440000-0000-0000-0000-000000000002"), null, 2, "{}", 0, "TXN-DEMO-0002", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "ProductImages",
                columns: new[] { "Id", "AltText", "CreatedAt", "DisplayOrder", "ImageUrl", "IsPrimary", "ProductId", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("22220000-0000-0000-0000-000000000001"), "Astrox 88D - 1", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 1, "/images/products/astrox88d-1.png", true, new Guid("abababab-abab-abab-abab-abababababab"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22220000-0000-0000-0000-000000000002"), "Astrox 88D - 2", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 2, "/images/products/astrox88d-2.png", false, new Guid("abababab-abab-abab-abab-abababababab"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22220000-0000-0000-0000-000000000003"), "Thruster K - 1", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 1, "/images/products/thrusterk-1.png", true, new Guid("cdcdcdcd-cdcd-cdcd-cdcd-cdcdcdcdcdcd"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22220000-0000-0000-0000-000000000004"), "Thruster K - 2", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 2, "/images/products/thrusterk-2.png", false, new Guid("cdcdcdcd-cdcd-cdcd-cdcd-cdcdcdcdcdcd"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22220000-0000-0000-0000-000000000005"), "Li-Ning Shoes - 1", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 1, "/images/products/lining-shoe-1.png", true, new Guid("efefefef-efef-efef-efef-efefefefefef"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22220000-0000-0000-0000-000000000006"), "Li-Ning Shoes - 2", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 2, "/images/products/lining-shoe-2.png", false, new Guid("efefefef-efef-efef-efef-efefefefefef"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22220000-0000-0000-0000-000000000007"), "Mizuno Shoes - 1", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 1, "/images/products/mizuno-shoe-1.png", true, new Guid("98989898-9898-9898-9898-989898989898"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22220000-0000-0000-0000-000000000008"), "Mizuno Shoes - 2", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), 2, "/images/products/mizuno-shoe-2.png", false, new Guid("98989898-9898-9898-9898-989898989898"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "ProductVariants",
                columns: new[] { "Id", "Color", "CreatedAt", "GripSize", "IsActive", "Material", "PriceAdjustment", "ProductId", "Size", "Sku", "Speed", "StockQuantity", "StringTension", "UpdatedAt", "Weight" },
                values: new object[,]
                {
                    { new Guid("11110000-0000-0000-0000-000000000001"), "Black/Orange", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "G5", true, "Graphite", 0m, new Guid("abababab-abab-abab-abab-abababababab"), "4U", "YONEX-AX88D-4U-G5", "8", 10, "24-28 lbs", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "4U" },
                    { new Guid("11110000-0000-0000-0000-000000000002"), "Black/Orange", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "G4", true, "Graphite", 100000m, new Guid("abababab-abab-abab-abab-abababababab"), "3U", "YONEX-AX88D-3U-G4", "8", 5, "24-28 lbs", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "3U" },
                    { new Guid("11110000-0000-0000-0000-000000000003"), "Blue", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "G5", true, "Graphite", 0m, new Guid("cdcdcdcd-cdcd-cdcd-cdcd-cdcdcdcdcdcd"), "4U", "VICTOR-TK-4U-G5", "7", 12, "24-28 lbs", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "4U" },
                    { new Guid("11110000-0000-0000-0000-000000000004"), "Blue", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "G4", true, "Graphite", 80000m, new Guid("cdcdcdcd-cdcd-cdcd-cdcd-cdcdcdcdcdcd"), "3U", "VICTOR-TK-3U-G4", "7", 6, "24-28 lbs", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "3U" },
                    { new Guid("11110000-0000-0000-0000-000000000005"), "Black", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "N/A", true, "Synthetic", 0m, new Guid("efefefef-efef-efef-efef-efefefefefef"), "41", "LINING-SHOE-41-BLK", "N/A", 20, "N/A", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "N/A" },
                    { new Guid("11110000-0000-0000-0000-000000000006"), "White", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "N/A", true, "Synthetic", 0m, new Guid("efefefef-efef-efef-efef-efefefefefef"), "42", "LINING-SHOE-42-WHT", "N/A", 18, "N/A", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "N/A" },
                    { new Guid("11110000-0000-0000-0000-000000000007"), "Black", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "N/A", true, "Synthetic", 0m, new Guid("98989898-9898-9898-9898-989898989898"), "41", "MIZUNO-SHOE-41-BLK", "N/A", 16, "N/A", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "N/A" },
                    { new Guid("11110000-0000-0000-0000-000000000008"), "White", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "N/A", true, "Synthetic", 0m, new Guid("98989898-9898-9898-9898-989898989898"), "42", "MIZUNO-SHOE-42-WHT", "N/A", 14, "N/A", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "N/A" }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "Comment", "CreatedAt", "IsApproved", "IsVerifiedPurchase", "OrderId", "ProductId", "Rating", "UpdatedAt", "UserId" },
                values: new object[] { new Guid("77770000-0000-0000-0000-000000000001"), "Giày êm, bám sân tốt, đáng tiền.", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), true, true, new Guid("44440000-0000-0000-0000-000000000001"), new Guid("98989898-9898-9898-9898-989898989898"), 5, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") });

            migrationBuilder.InsertData(
                table: "CartItems",
                columns: new[] { "Id", "CartId", "CreatedAt", "ProductVariantId", "Quantity", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("33330000-0000-0000-0000-000000000001"), new Guid("78787878-7878-7878-7878-787878787878"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("11110000-0000-0000-0000-000000000001"), 1, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33330000-0000-0000-0000-000000000002"), new Guid("78787878-7878-7878-7878-787878787878"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("11110000-0000-0000-0000-000000000005"), 1, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33330000-0000-0000-0000-000000000003"), new Guid("56565656-5656-5656-5656-565656565656"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("11110000-0000-0000-0000-000000000003"), 2, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33330000-0000-0000-0000-000000000004"), new Guid("56565656-5656-5656-5656-565656565656"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("11110000-0000-0000-0000-000000000008"), 1, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "Id", "CreatedAt", "OrderId", "ProductName", "ProductVariantId", "Quantity", "Subtotal", "UnitPrice", "UpdatedAt", "VariantInfo" },
                values: new object[,]
                {
                    { new Guid("55550000-0000-0000-0000-000000000001"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("44440000-0000-0000-0000-000000000001"), "Mizuno Badminton Shoes", new Guid("11110000-0000-0000-0000-000000000008"), 1, 1700000m, 1700000m, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Size 42 / White" },
                    { new Guid("55550000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("44440000-0000-0000-0000-000000000002"), "Yonex Astrox 88D Pro", new Guid("11110000-0000-0000-0000-000000000001"), 1, 3900000m, 3900000m, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "4U / G5 / Black/Orange" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_UserId_IsDefault",
                table: "Addresses",
                columns: new[] { "UserId", "IsDefault" });

            migrationBuilder.CreateIndex(
                name: "IX_Brands_Slug",
                table: "Brands",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartId_ProductVariantId",
                table: "CartItems",
                columns: new[] { "CartId", "ProductVariantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductVariantId",
                table: "CartItems",
                column: "ProductVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserId",
                table: "Carts",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                table: "Categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductVariantId",
                table: "OrderDetails",
                column: "ProductVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNumber",
                table: "Orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_VoucherId",
                table: "Orders",
                column: "VoucherId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OrderId",
                table: "Payments",
                column: "OrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductId",
                table: "ProductImages",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_BrandId",
                table: "Products",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Slug",
                table: "Products",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariants_ProductId",
                table: "ProductVariants",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariants_Sku",
                table: "ProductVariants",
                column: "Sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_OrderId",
                table: "Reviews",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ProductId_IsApproved",
                table: "Reviews",
                columns: new[] { "ProductId", "IsApproved" });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockHistories_CreatedByUserId",
                table: "StockHistories",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockHistories_ProductVariantId_CreatedAt",
                table: "StockHistories",
                columns: new[] { "ProductVariantId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_StockHistories_ReferenceCode",
                table: "StockHistories",
                column: "ReferenceCode");

            migrationBuilder.CreateIndex(
                name: "IX_StockImportDetails_ProductVariantId",
                table: "StockImportDetails",
                column: "ProductVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_StockImportDetails_StockImportId",
                table: "StockImportDetails",
                column: "StockImportId");

            migrationBuilder.CreateIndex(
                name: "IX_StockImports_CreatedByUserId",
                table: "StockImports",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockImports_ImportCode",
                table: "StockImports",
                column: "ImportCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockImports_SupplierId",
                table: "StockImports",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vouchers_Code",
                table: "Vouchers",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vouchers_IsActive_StartDate_EndDate",
                table: "Vouchers",
                columns: new[] { "IsActive", "StartDate", "EndDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Addresses");

            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "ProductImages");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "StockHistories");

            migrationBuilder.DropTable(
                name: "StockImportDetails");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "ProductVariants");

            migrationBuilder.DropTable(
                name: "StockImports");

            migrationBuilder.DropTable(
                name: "Vouchers");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Brands");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
