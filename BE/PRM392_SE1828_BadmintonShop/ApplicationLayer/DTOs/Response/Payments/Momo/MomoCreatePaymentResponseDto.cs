using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.Response.Payments.Momo
{
    public class MomoCreatePaymentResponseDto
    {
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;

        public string? PayUrl { get; set; }
        public string? Deeplink { get; set; }
        public string? QrCodeUrl { get; set; }

        public string? RequestId { get; set; }
        public string? OrderId { get; set; }
    }
}
