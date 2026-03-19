using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.InterfaceRepository
{
    public interface IStockImportDetailRepository : IGenericRepository<StockImportDetail>
    {
        // Lấy chi tiết phiếu nhập kho theo ID phiếu nhập
        Task<IEnumerable<StockImportDetail>> GetByStockImportIdAsync(Guid stockImportId);

        // Lấy chi tiết phiếu nhập kho kèm thông tin sản phẩm
        Task<IEnumerable<StockImportDetail>> GetByStockImportIdWithProductAsync(Guid stockImportId);

        // Lấy lịch sử nhập kho của một variant sản phẩm
        Task<IEnumerable<StockImportDetail>> GetByProductVariantIdAsync(Guid productVariantId);

        // Lấy chi tiết theo ID kèm thông tin liên quan
        Task<StockImportDetail?> GetByIdWithDetailsAsync(Guid id);
    }
}
