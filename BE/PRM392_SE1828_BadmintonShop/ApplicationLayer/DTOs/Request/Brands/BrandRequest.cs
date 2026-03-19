using System;
using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTOs.Request.Brands
{
    public class CreateBrandReq
    {
        [Required(ErrorMessage = "Tên th??ng hi?u là b?t bu?c")]
        [StringLength(100)]
        public string BrandName { get; set; }

        [StringLength(100)]
        public string? Slug { get; set; }

        public string? Description { get; set; }

        [StringLength(255)]
        public string? LogoUrl { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateBrandReq
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Tên th??ng hi?u là b?t bu?c")]
        [StringLength(100)]
        public string BrandName { get; set; }

        [StringLength(100)]
        public string? Slug { get; set; }

        public string? Description { get; set; }

        [StringLength(255)]
        public string? LogoUrl { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        public bool IsActive { get; set; }
    }
}
