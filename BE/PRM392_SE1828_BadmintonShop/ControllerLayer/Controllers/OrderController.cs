using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Orders;
using ApplicationLayer.Services.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ControllerLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserOrders([FromQuery] PaginationReq pagination)
        {
            var result = await _orderService.GetUserOrdersAsync(pagination);
            return StatusCode((int)result.Code, result);
        }

        // Lấy chi tiết đơn hàng (user chỉ xem được đơn của mình)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            var result = await _orderService.GetOrderByIdAsync(id);
            return StatusCode((int)result.Code, result);
        }

        // User tạo đơn hàng từ giỏ hàng
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _orderService.CreateOrderAsync(request);
            return StatusCode((int)result.Code, result);
        }


        // User hủy đơn hàng của mình
        [HttpPost("cancel")]
        public async Task<IActionResult> CancelOrder([FromBody] CancelOrderReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _orderService.CancelOrderAsync(request);
            return StatusCode((int)result.Code, result);
        }

        // [Admin] Lấy tất cả đơn hàng với filter
        [HttpGet("admin/all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders([FromQuery] OrderSearchReq request)
        {
            var result = await _orderService.GetAllOrdersAsync(request);
            return StatusCode((int)result.Code, result);
        }

        /// <summary>
        /// [Admin] Lấy chi tiết đơn hàng bất kỳ (không kiểm tra quyền sở hữu)
        /// </summary>
        [HttpGet("admin/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminGetOrderById(Guid id)
        {
            var result = await _orderService.AdminGetOrderByIdAsync(id);
            return StatusCode((int)result.Code, result);
        }

        // [Admin] Tạo đơn hàng trực tiếp (không qua giỏ hàng)
        // Khách gọi điện đặt hàng, Admin tạo đơn giúp
        [HttpPost("admin/create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminCreateOrder([FromBody] AdminCreateOrderReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _orderService.AdminCreateOrderAsync(request);
            return StatusCode((int)result.Code, result);
        }

        // [Admin] Cập nhật trạng thái đơn hàng
        [HttpPut("admin/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateOrderStatus([FromBody] UpdateOrderStatusReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _orderService.UpdateOrderStatusAsync(request);
            return StatusCode((int)result.Code, result);
        }

        // [Admin] Cập nhật thông tin đơn hàng (tên, SĐT, địa chỉ, phí ship, giảm giá...)
        [HttpPut("admin/update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminUpdateOrder([FromBody] AdminUpdateOrderReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _orderService.AdminUpdateOrderAsync(request);
            return StatusCode((int)result.Code, result);
        }

        // [Admin] Hủy đơn hàng bất kỳ
        [HttpPost("admin/cancel")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminCancelOrder([FromBody] AdminCancelOrderReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _orderService.AdminCancelOrderAsync(request);
            return StatusCode((int)result.Code, result);
        }

        // [Admin] Xóa đơn hàng (soft delete)
        [HttpDelete("admin/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDeleteOrder(Guid id)
        {
            var result = await _orderService.AdminDeleteOrderAsync(id);
            return StatusCode((int)result.Code, result);
        }
    }
}
