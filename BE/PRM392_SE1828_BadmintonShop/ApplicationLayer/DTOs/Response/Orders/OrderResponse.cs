using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.DTOs.Response.Orders
{
    public class OrderResp
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; }
        public OrderStatus Status { get; set; }
        public string StatusDisplay { get; set; }
        public string RecipientName { get; set; }
        public string RecipientPhone { get; set; }
        public string ShippingAddress { get; set; }
        public decimal Subtotal { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string PaymentMethodDisplay { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public string PaymentStatusDisplay { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<OrderDetailResp>? OrderDetails { get; set; }
    }

    public class OrderListResp
    {
        public List<OrderResp> Orders { get; set; }
        public PaginationResp Pagination { get; set; }
    }

    public class OrderDetailResp
    {
        public Guid Id { get; set; }
        public Guid ProductVariantId { get; set; }
        public string ProductName { get; set; }
        public string? VariantInfo { get; set; }
        public string? ImageUrl { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class OrderDetailFullResp : OrderResp
    {
        public string? VoucherCode { get; set; }
        public string? CancelledReason { get; set; }
        public DateTime? CancelledAt { get; set; }
        public PaymentResp? Payment { get; set; }
    }

    public class PaymentResp
    {
        public Guid Id { get; set; }
        public string? TransactionId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus Status { get; set; }
        public decimal Amount { get; set; }
        public DateTime? PaidAt { get; set; }
    }
}
