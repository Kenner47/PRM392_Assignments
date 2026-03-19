using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.Request.Payments.Momo
{
    public class MomoCreatePaymentRequestDto
    {
        // Mã đơn hàng bên hệ thống bạn (tự tạo)
        public string? OrderId { get; set; }

        // Số tiền VND (vd: 20000)
        public long Amount { get; set; }

        // Mô tả hiển thị trên MoMo
        public string OrderInfo { get; set; } = "Thanh toán MoMo";

        // Optional: base64 hoặc "" (để "" cũng ok)
        public string ExtraData { get; set; } = "";
    }
}
