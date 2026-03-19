using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.Request.Products
{
    public class CreateProductReq
    {
        [Required]
        public Guid CategoryId { get; set; }

        [Required]
        public Guid BrandId { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        [StringLength(200)]
        public string ProductName { get; set; }

        [StringLength(200)]
        public string? Slug { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal BasePrice { get; set; }

        public bool IsActive { get; set; } = true;

        public List<CreateProductVariantReq>? Variants { get; set; }

        // ĐÃ THÊM DÒNG NÀY ĐỂ MAPPING CHÍNH XÁC VỚI ANDROID
        [System.Text.Json.Serialization.JsonPropertyName("imageUrls")]
        public List<string>? ImageUrls { get; set; }
    }

    public class UpdateProductReq
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid CategoryId { get; set; }

        [Required]
        public Guid BrandId { get; set; }

        [Required(ErrorMessage = "Tên s?n ph?m là b?t bu?c")]
        [StringLength(200)]
        public string ProductName { get; set; }

        [StringLength(200)]
        public string? Slug { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal BasePrice { get; set; }

        public bool IsActive { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("imageUrls")]
        public List<string>? ImageUrls { get; set; }
    }

    public class CreateProductVariantReq
    {
        [Required]
        [StringLength(50)]
        public string Sku { get; set; }

        [StringLength(50)]
        public string? Size { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        [StringLength(50)]
        public string? Weight { get; set; }

        [StringLength(50)]
        public string? GripSize { get; set; }

        [StringLength(50)]
        public string? StringTension { get; set; }

        [StringLength(50)]
        public string? Speed { get; set; }

        [StringLength(200)]
        public string? Material { get; set; }

        public decimal PriceAdjustment { get; set; } = 0;

        [Required]
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateProductVariantReq
    {
        [Required]
        public Guid Id { get; set; }

        [StringLength(50)]
        public string? Size { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        public decimal PriceAdjustment { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        public bool IsActive { get; set; }
    }

    public class ProductSearchReq : PaginationReq
    {
        public string? Keyword { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? BrandId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SortBy { get; set; } // price_asc, price_desc, name, newest
    }
}
