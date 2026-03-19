using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.Request.Carts
{
    public class AddToCartReq
    {
        [Required]
        public Guid ProductVariantId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "S? l??ng ph?i l?n h?n 0")]
        public int Quantity { get; set; }
    }

    public class UpdateCartItemReq
    {
        [Required]
        public Guid CartItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "S? l??ng ph?i l?n h?n 0")]
        public int Quantity { get; set; }
    }

    public class RemoveCartItemReq
    {
        [Required]
        public Guid CartItemId { get; set; }
    }
}
