using System;
using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTOs.Request.Vouchers
{
    public class CreateVoucherReq
    {
        [Required(ErrorMessage = "Mã voucher là b?t bu?c")]
        [StringLength(50)]
        public string Code { get; set; }

        [Required(ErrorMessage = "Tên voucher là b?t bu?c")]
        [StringLength(200)]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal DiscountAmount { get; set; } = 0;

        [Range(0, 100)]
        public decimal DiscountPercentage { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal MinimumOrderAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal MaximumDiscountAmount { get; set; } = 0;

        [Range(1, int.MaxValue)]
        public int UsageLimit { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateVoucherReq
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Mã voucher là b?t bu?c")]
        [StringLength(50)]
        public string Code { get; set; }

        [Required(ErrorMessage = "Tên voucher là b?t bu?c")]
        [StringLength(200)]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal DiscountAmount { get; set; }

        [Range(0, 100)]
        public decimal DiscountPercentage { get; set; }

        [Range(0, double.MaxValue)]
        public decimal MinimumOrderAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal MaximumDiscountAmount { get; set; }

        [Range(1, int.MaxValue)]
        public int UsageLimit { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }
    }

    public class ValidateVoucherReq
    {
        [Required(ErrorMessage = "Mã voucher là b?t bu?c")]
        public string Code { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal OrderAmount { get; set; }
    }
}
