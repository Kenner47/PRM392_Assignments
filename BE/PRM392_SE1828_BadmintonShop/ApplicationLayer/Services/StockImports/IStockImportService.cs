using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.StockImports;
using ApplicationLayer.DTOs.Response.StockImports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.StockImports
{
    public interface IStockImportService
    {
        //Tạo phiếu nhập kho mới
        Task<ApiResponse<StockImportFullResp>> CreateStockImportAsync(CreateStockImportReq request);

        // Lấy thông tin phiếu nhập kho theo ID
        Task<ApiResponse<StockImportFullResp>> GetStockImportByIdAsync(Guid id);

        // Lấy thông tin phiếu nhập kho theo mã phiếu
        Task<ApiResponse<StockImportFullResp>> GetStockImportByCodeAsync(string importCode);

        // Tìm kiếm phiếu nhập kho
        Task<ApiResponse<StockImportListResp>> SearchStockImportsAsync(SearchStockImportReq request);

        // Cập nhật trạng thái phiếu nhập kho
        Task<ApiResponse<StockImportResp>> UpdateStockImportStatusAsync(UpdateStockImportStatusReq request);

        /// Duyệt phiếu nhập kho (Pending -> Approved)
        Task<ApiResponse<StockImportResp>> ApproveStockImportAsync(Guid stockImportId);

        // Hoàn thành phiếu nhập kho (Approved -> Completed) - Cập nhật tồn kho
        Task<ApiResponse<StockImportResp>> CompleteStockImportAsync(Guid stockImportId);

        // Hủy phiếu nhập kho
        Task<ApiResponse<StockImportResp>> CancelStockImportAsync(Guid stockImportId, string? reason);

        // Lấy lịch sử biến động kho theo variant sản phẩm
        Task<ApiResponse<StockHistoryListResp>> GetStockHistoryByVariantAsync(Guid productVariantId, PaginationReq pagination);

        // Tìm kiếm lịch sử biến động kho
        Task<ApiResponse<StockHistoryListResp>> SearchStockHistoriesAsync(SearchStockHistoryReq request);

        // Lấy thống kê tồn kho của variant
        Task<ApiResponse<ProductVariantStockResp>> GetProductVariantStockInfoAsync(Guid productVariantId);
    }
}
