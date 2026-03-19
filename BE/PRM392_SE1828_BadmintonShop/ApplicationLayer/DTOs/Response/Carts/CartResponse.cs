using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.Response.Carts
{
    public class CartResp
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public List<CartItemResp> Items { get; set; }
        public decimal Subtotal { get; set; }
        public int TotalItems { get; set; }
    }

    public class CartItemResp
    {
        public Guid Id { get; set; }
        public Guid ProductVariantId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string? Size { get; set; }
        public string? Color { get; set; }
        public string Sku { get; set; }
        public string? ImageUrl { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
        public int StockQuantity { get; set; }
        public bool IsAvailable { get; set; }
    }
}
