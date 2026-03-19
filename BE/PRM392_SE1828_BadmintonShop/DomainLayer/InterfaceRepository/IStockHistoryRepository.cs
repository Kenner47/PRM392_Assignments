using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace DomainLayer.InterfaceRepository
{
    public interface IStockHistoryRepository : IGenericRepository<StockHistory>
    {
        // Lấy lịch sử biến động kho theo variant sản phẩm
        Task<IEnumerable<StockHistory>> GetByProductVariantIdAsync(Guid productVariantId);

        // Lấy lịch sử biến động kho theo loại giao dịch
        Task<IEnumerable<StockHistory>> GetByTransactionTypeAsync(StockTransactionType transactionType);

        // Lấy lịch sử biến động kho theo mã tham chiếu (ImportCode, OrderCode...)
        Task<IEnumerable<StockHistory>> GetByReferenceCodeAsync(string referenceCode);

        //Lấy lịch sử biến động kho theo ID tham chiếu (StockImportId, OrderId...)
        Task<IEnumerable<StockHistory>> GetByReferenceIdAsync(Guid referenceId);

        // Lấy lịch sử biến động kho theo khoảng thời gian
        Task<IEnumerable<StockHistory>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);

        // Tìm kiếm và phân trang lịch sử biến động kho
        Task<(IEnumerable<StockHistory> Items, int TotalCount)> SearchStockHistoriesAsync(
            Guid? productVariantId,
            StockTransactionType? transactionType,
            string? referenceCode,
            DateTime? fromDate,
            DateTime? toDate,
            int page,
            int pageSize);

        // Lấy lịch sử biến động kho mới nhất của một variant
        Task<StockHistory?> GetLatestByProductVariantIdAsync(Guid productVariantId);
    }
}
