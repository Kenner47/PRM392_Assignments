using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.Request.Payments.Momo
{
    public class MomoQueryRequestDto
    {
        public string OrderId { get; set; } = string.Empty;
    }
}
