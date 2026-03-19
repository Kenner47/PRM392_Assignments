using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Orders;
using ApplicationLayer.DTOs.Response.Orders;
using System;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.Services.Orders
{
    public interface IOrderService
    {
        // ===== USER METHODS =====
        Task<ApiResponse<OrderResp>> CreateOrderAsync(CreateOrderReq request);
        Task<ApiResponse<OrderListResp>> GetUserOrdersAsync(PaginationReq pagination);
        Task<ApiResponse<OrderDetailFullResp>> GetOrderByIdAsync(Guid orderId);
        Task<ApiResponse<bool>> CancelOrderAsync(CancelOrderReq request);

        // ===== ADMIN METHODS =====
        // Admin tạo đơn hàng trực tiếp (không qua Cart)
        Task<ApiResponse<OrderResp>> AdminCreateOrderAsync(AdminCreateOrderReq request);

        // Admin lấy tất cả đơn hàng với filter
        Task<ApiResponse<OrderListResp>> GetAllOrdersAsync(OrderSearchReq request);

        // Admin lấy chi tiết đơn hàng (không kiểm tra quyền sở hữu)
        Task<ApiResponse<OrderDetailFullResp>> AdminGetOrderByIdAsync(Guid orderId);

        // Admin cập nhật trạng thái đơn hàng
        Task<ApiResponse<OrderResp>> UpdateOrderStatusAsync(UpdateOrderStatusReq request);

        // Admin cập nhật thông tin đơn hàng
        Task<ApiResponse<OrderResp>> AdminUpdateOrderAsync(AdminUpdateOrderReq request);

        // Admin hủy đơn hàng
        Task<ApiResponse<bool>> AdminCancelOrderAsync(AdminCancelOrderReq request);

        // Admin xóa đơn hàng (soft delete)
        Task<ApiResponse<bool>> AdminDeleteOrderAsync(Guid orderId);
    }
}
