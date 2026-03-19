using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.DTOs.Request.Orders
{
    public class CreateOrderReq
    {
        public Guid? AddressId { get; set; }

        // Nếu không có AddressId, phải nhập thông tin giao hàng
        [StringLength(100)]
        public string? RecipientName { get; set; }

        [StringLength(20)]
        public string? RecipientPhone { get; set; }

        public string? ShippingAddress { get; set; }

        public Guid? VoucherId { get; set; }

        [Required]
        public PaymentMethod PaymentMethod { get; set; }

        public string? Notes { get; set; }
    }

    // DTO để Admin tạo đơn hàng trực tiếp (không qua Cart)
    // Khách gọi điện đặt hàng, Admin tạo đơn giúp
    public class AdminCreateOrderReq
    {
        // ID của user đặt hàng (có thể null nếu khách vãng lai)
        public Guid? UserId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên người nhận")]
        [StringLength(100)]
        public string RecipientName { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(20)]
        public string RecipientPhone { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        public string ShippingAddress { get; set; } = null!;

        // Danh sách sản phẩm đặt hàng
        [Required(ErrorMessage = "Vui lòng chọn ít nhất 1 sản phẩm")]
        [MinLength(1, ErrorMessage = "Vui lòng chọn ít nhất 1 sản phẩm")]
        public List<AdminOrderItemReq> Items { get; set; } = new();

        public Guid? VoucherId { get; set; }

        [Required]
        public PaymentMethod PaymentMethod { get; set; }


        // Phí ship (admin có thể set tùy ý, mặc định 0 = free ship)
        public decimal ShippingFee { get; set; } = 0;

        public string? Notes { get; set; }
    }

    // Item trong đơn hàng Admin tạo
    public class AdminOrderItemReq
    {
        [Required]
        public Guid ProductVariantId { get; set; }

        [Required]
        [Range(1, 999, ErrorMessage = "Số lượng phải từ 1-999")]
        public int Quantity { get; set; }

        // Giá tùy chỉnh (nếu null sẽ lấy giá mặc định từ hệ thống)
        public decimal? CustomPrice { get; set; }
    }

    public class AdminUpdateOrderReq
    {
        [Required]
        public Guid OrderId { get; set; }

        [StringLength(100)]
        public string? RecipientName { get; set; }

        [StringLength(20)]
        public string? RecipientPhone { get; set; }

        public string? ShippingAddress { get; set; }

        public decimal? ShippingFee { get; set; }

        public decimal? DiscountAmount { get; set; }

        public string? Notes { get; set; }
    }

    public class UpdateOrderStatusReq
    {
        [Required]
        public Guid OrderId { get; set; }

        [Required]
        public OrderStatus Status { get; set; }

        public string? Notes { get; set; }
    }

    public class CancelOrderReq
    {
        [Required]
        public Guid OrderId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập lý do hủy đơn")]
        public string Reason { get; set; } = null!;
    }

    /// <summary>
    /// Admin hủy đơn hàng (không cần kiểm tra quyền sở hữu)
    /// </summary>
    public class AdminCancelOrderReq
    {
        [Required]
        public Guid OrderId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập lý do hủy đơn")]
        public string Reason { get; set; } = null!;
    }

    public class OrderSearchReq : PaginationReq
    {
        public OrderStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? OrderNumber { get; set; }
        public Guid? UserId { get; set; }
        public string? RecipientPhone { get; set; }
    }
}
