using ApplicationLayer.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.DTOs.Request.StockImports
{
    public class CreateStockImportReq
    {
        [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp")]
        public Guid SupplierId { get; set; }

        [StringLength(500)]
        public string? Note { get; set; }

        [Required(ErrorMessage = "Vui lòng thêm ít nhất một sản phẩm")]
        [MinLength(1, ErrorMessage = "Phiếu nhập phải có ít nhất một sản phẩm")]
        public List<CreateStockImportDetailReq> Details { get; set; } = new();
    }

    public class CreateStockImportDetailReq
    {
        [Required(ErrorMessage = "Vui lòng chọn sản phẩm")]
        public Guid ProductVariantId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập đơn giá")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Đơn giá phải lớn hơn 0")]
        public decimal UnitPrice { get; set; }

        [StringLength(200)]
        public string? Note { get; set; }
    }

    public class UpdateStockImportStatusReq
    {
        [Required(ErrorMessage = "Vui lòng chọn phiếu nhập")]
        public Guid StockImportId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn trạng thái")]
        public StockImportStatus Status { get; set; }

        [StringLength(500)]
        public string? Note { get; set; }
    }

    public class SearchStockImportReq : PaginationReq
    {
        public string? ImportCode { get; set; }
        public Guid? SupplierId { get; set; }
        public StockImportStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class SearchStockHistoryReq : PaginationReq
    {
        public Guid? ProductVariantId { get; set; }
        public StockTransactionType? TransactionType { get; set; }
        public string? ReferenceCode { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
