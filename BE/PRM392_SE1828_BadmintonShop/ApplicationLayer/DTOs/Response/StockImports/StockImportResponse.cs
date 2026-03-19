using ApplicationLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.DTOs.Response.StockImports
{
    public class StockImportResp
    {
        public Guid Id { get; set; }
        public string ImportCode { get; set; } = string.Empty;
        public Guid SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public Guid CreatedByUserId { get; set; }
        public string CreatedByUserName { get; set; } = string.Empty;
        public DateTime ImportDate { get; set; }
        public decimal TotalAmount { get; set; }
        public StockImportStatus Status { get; set; }
        public string StatusDisplay { get; set; } = string.Empty;
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class StockImportDetailResp
    {
        public Guid Id { get; set; }
        public Guid StockImportId { get; set; }
        public Guid ProductVariantId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string VariantInfo { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Note { get; set; }
    }

    public class StockImportFullResp : StockImportResp
    {
        public List<StockImportDetailResp> Details { get; set; } = new();
    }

    public class StockImportListResp
    {
        public List<StockImportResp> StockImports { get; set; } = new();
        public PaginationResp Pagination { get; set; } = new();
    }

    public class StockHistoryResp
    {
        public Guid Id { get; set; }
        public Guid ProductVariantId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string VariantInfo { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public StockTransactionType TransactionType { get; set; }
        public string TransactionTypeDisplay { get; set; } = string.Empty;
        public int QuantityChange { get; set; }
        public int StockBefore { get; set; }
        public int StockAfter { get; set; }
        public string? ReferenceCode { get; set; }
        public Guid? ReferenceId { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public string? CreatedByUserName { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class StockHistoryListResp
    {
        public List<StockHistoryResp> StockHistories { get; set; } = new();
        public PaginationResp Pagination { get; set; } = new();
    }

    public class ProductVariantStockResp
    {
        public Guid ProductVariantId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string VariantInfo { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int TotalImported { get; set; }
        public int TotalExported { get; set; }
        public DateTime? LastImportDate { get; set; }
    }
}
