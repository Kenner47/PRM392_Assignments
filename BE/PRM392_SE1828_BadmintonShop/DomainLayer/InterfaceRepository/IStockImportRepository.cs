using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace DomainLayer.InterfaceRepository
{
    public interface IStockImportRepository : IGenericRepository<StockImport>
    {
        // Lấy phiếu nhập kho theo mã phiếu
        Task<StockImport?> GetByImportCodeAsync(string importCode);

        // Lấy phiếu nhập kho kèm chi tiết
        Task<StockImport?> GetByIdWithDetailsAsync(Guid id);

        // Lấy danh sách phiếu nhập kho theo nhà cung cấp
        Task<IEnumerable<StockImport>> GetBySupplierIdAsync(Guid supplierId);

        // Lấy danh sách phiếu nhập kho theo trạng thái
        Task<IEnumerable<StockImport>> GetByStatusAsync(StockImportStatus status);

        // Lấy danh sách phiếu nhập kho theo khoảng thời gian
        Task<IEnumerable<StockImport>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);

        // Tìm kiếm và phân trang phiếu nhập kho
        Task<(IEnumerable<StockImport> Items, int TotalCount)> SearchStockImportsAsync(
            string? importCode,
            Guid? supplierId,
            StockImportStatus? status,
            DateTime? fromDate,
            DateTime? toDate,
            int page,
            int pageSize);

        // Sinh mã phiếu nhập kho tự động
        Task<string> GenerateImportCodeAsync();
    }
}
