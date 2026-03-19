using System;
using System.Collections.Generic;

namespace ApplicationLayer.DTOs.Response.Vouchers
{
    public class VoucherResp
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal MinimumOrderAmount { get; set; }
        public decimal MaximumDiscountAmount { get; set; }
        public int UsageLimit { get; set; }
        public int UsedCount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsValid { get; set; }
        public string? InvalidReason { get; set; }
    }

    public class VoucherListResp
    {
        public List<VoucherResp> Vouchers { get; set; }
        public PaginationResp? Pagination { get; set; }
    }

    public class VoucherValidationResp
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
        public decimal DiscountAmount { get; set; }
        public VoucherResp? Voucher { get; set; }
    }
}
