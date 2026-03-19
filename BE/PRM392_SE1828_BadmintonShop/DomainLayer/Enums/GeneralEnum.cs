using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Enums
{
    public class GeneralEnum
    {
        public enum UserRoleEnum
        {
            Admin = 1,
            User = 2,
            Guest = 3,
            Supplier = 4
        }

        public enum UserStatusEnum
        {
            Active = 1,
            Inactive = 2,
            Suspended = 3
        }

        public enum OrderStatus
        {
            Pending = 0,
            Confirmed = 1,
            Processing = 2,
            Shipping = 3,
            Delivered = 4,
            Completed = 5,
            Cancelled = 6,
            Returned = 7
        }

        public enum PaymentMethod
        {
            Momo = 0,
            VNPay = 1,
            COD = 2
        }

        public enum PaymentStatus
        {
            Pending = 0,
            Paid = 1,
            Failed = 2,
            Refunded = 3,
            PartialRefund = 4
        }

        public enum ResponseCode
        {
            Success = 200,
            BadRequest = 400,
            Unauthorized = 401,
            Forbidden = 403,
            NotFound = 404,
            InternalError = 500
        }

        //Trạng thái phiếu nhập kho
        public enum StockImportStatus
        {
            Pending = 0,        // Chờ duyệt
            Approved = 1,       // Đã duyệt
            Completed = 2,      // Hoàn thành (đã nhập kho)
            Cancelled = 3       // Đã hủy
        }

        // Loại giao dịch kho

        public enum StockTransactionType
        {
            Import = 0,         // Nhập kho từ nhà cung cấp
            Export = 1,         // Xuất kho (bán hàng)
            Adjustment = 2,     // Điều chỉnh tồn kho
            Return = 3,         // Trả hàng từ khách
            Damage = 4,         // Hàng hỏng/mất
            Transfer = 5        // Chuyển kho
        }
    }
}
