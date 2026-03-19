using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.Response.Payments.Momo
{
    public class MomoQueryResponseDto
    {
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;

        public string? OrderId { get; set; }
        public long Amount { get; set; }
        public long TransId { get; set; }

        public string? PayType { get; set; }
        public long ResponseTime { get; set; }
        public string? ExtraData { get; set; }
    }
}
