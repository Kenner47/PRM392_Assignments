using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.Response.Products
{
    public class ProductResp
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public Guid BrandId { get; set; }
        public string BrandName { get; set; }
        public string ProductName { get; set; }
        public string Slug { get; set; }
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public bool IsActive { get; set; }
        public List<ProductImageResp>? Images { get; set; }
        public List<ProductVariantResp>? Variants { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ProductListResp
    {
        public List<ProductResp> Products { get; set; }
        public PaginationResp Pagination { get; set; }
    }

    public class ProductVariantResp
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string Sku { get; set; }
        public string? Size { get; set; }
        public string? Color { get; set; }
        public string? Weight { get; set; }
        public string? GripSize { get; set; }
        public string? StringTension { get; set; }
        public string? Speed { get; set; }
        public string? Material { get; set; }
        public decimal PriceAdjustment { get; set; }
        public decimal FinalPrice { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
    }

    public class ProductImageResp
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; }
        public string? AltText { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class ProductDetailResp : ProductResp
    {
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
    }
}
